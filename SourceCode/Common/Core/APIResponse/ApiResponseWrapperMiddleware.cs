using Common.Core.APIResponse;

namespace Core.APIResponse
{
    public class ApiResponseWrapperMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiResponseWrapperMiddleware(RequestDelegate next) { _next = next; }

        public async Task Invoke(HttpContext context)
        {
            // Skip non-API requests (Swagger, static files, etc.)
            var path = context.Request.Path.Value ?? string.Empty;
            if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/health", StringComparison.OrdinalIgnoreCase) ||
                !path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var originalBodyStream = context.Response.Body;

            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            await _next(context);

            memoryStream.Seek(0, SeekOrigin.Begin);

            // Skip non-success status codes or non-JSON content types
            var contentType = context.Response.ContentType ?? string.Empty;
            if (context.Response.StatusCode < 200 ||
                context.Response.StatusCode >= 300 ||
                !contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                memoryStream.Seek(0, SeekOrigin.Begin);
                context.Response.Body = originalBodyStream;
                await memoryStream.CopyToAsync(originalBodyStream);
                return;
            }

            var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

            // Nếu không có content thì trả lại luôn
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                context.Response.Body = originalBodyStream;
                return;
            }

            JToken jsonToken;
            try
            {
                jsonToken = JToken.Parse(responseBody);
            }
            catch (JsonReaderException)
            {
                // Not valid JSON, pass through as-is
                memoryStream.Seek(0, SeekOrigin.Begin);
                context.Response.Body = originalBodyStream;
                await memoryStream.CopyToAsync(originalBodyStream);
                return;
            }

            object finalResponse;

            // ===== 1. Nếu đã là ApiResponse (có Metadata + Data) =====
            if (jsonToken is JObject jsonObject &&
                jsonObject.ContainsKey("Metadata") &&
                jsonObject.ContainsKey("Data"))
            {
                finalResponse = jsonObject;
            }
            // ===== 2. Nếu là StatusResult =====
            else if (jsonToken is JObject statusObject &&
                statusObject.TryGetValue("Status", out var statusProp))
            {
                string code = statusProp.ToString();

                string message = statusObject.TryGetValue("Message", out var msgProp) ? msgProp.ToString() : code;

                object data = null;
                if (statusObject.TryGetValue("Data", out var dataProp))
                {
                    data = dataProp;
                }

                finalResponse = new ApiResponse<object>
                {
                    Metadata =
                        new ApiResponseMetadata { Code = code, Message = message, RequestId = context.TraceIdentifier },
                    Data = data
                };
            }
            // ===== 3. Raw object → wrap =====
            else
            {
                finalResponse = new ApiResponse<object>
                {
                    Metadata =
                        new ApiResponseMetadata
                        {
                            Code = "GEN-0",
                            Message = "Success",
                            RequestId = context.TraceIdentifier
                        },
                    Data = jsonToken
                };
            }

            var json = JsonConvert.SerializeObject(finalResponse, new JsonSerializerSettings
            {
                ContractResolver = null, // giữ nguyên PascalCase
                Formatting = Formatting.None
            });

            context.Response.Body = originalBodyStream;
            context.Response.ContentType = "application/json";
            context.Response.ContentLength = Encoding.UTF8.GetByteCount(json);

            await context.Response.WriteAsync(json);
        }
    }
}
