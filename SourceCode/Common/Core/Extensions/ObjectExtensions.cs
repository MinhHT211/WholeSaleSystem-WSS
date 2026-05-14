using Common.Core.APIResponse;
using Core.Extensions;

namespace Common.Core.Utilities.Extension
{
    public static class ObjectExtensions
    {
        public static ApiResponse<IEnumerable<TData>> GenerateResponse<TData>(this IEnumerable<TData> data)
        {
            return ApiResponse<IEnumerable<TData>>.Generate(data);
        }

        public static ApiResponse<IList<TData>> GenerateResponse<TData>(this IList<TData> data)
        {
            return ApiResponse<IList<TData>>.Generate(data);
        }

        public static T ToObject<T>(this string response, bool nameCaseInsensitive = true)
        {
            if (string.IsNullOrEmpty(response)) return Activator.CreateInstance<T>();
            try
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto,
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects,
                    NullValueHandling = NullValueHandling.Ignore
                };

                var responseObject = JsonConvert.DeserializeObject<T>(response, settings);
                return responseObject ?? Activator.CreateInstance<T>();
            }
            catch
            {
                return Activator.CreateInstance<T>();
            }
        }


        public static string ConvertObjectToString(this object obj, bool indented = true)
        {
            var jsonSerializerSettings = new JsonSerializerSettings
            {
                Formatting = indented ? Formatting.Indented : Formatting.None,
                NullValueHandling = NullValueHandling.Ignore,
                PreserveReferencesHandling = PreserveReferencesHandling.Objects
            };
            return JsonConvert.SerializeObject(obj, jsonSerializerSettings);
        }

        public static (bool, string) GetRequest(HttpContext context, string exception)
        {
            return GetRequestAsync(context, exception).Result;
        }

        public static async Task<(bool, string)> GetRequestAsync(HttpContext context, string exception)
        {
            var injectedRequestStream = new MemoryStream();

            try
            {
                if (context.Request.Body.CanSeek)
                {
                    context.Request.Body.Seek(0, SeekOrigin.Begin);
                }
                var bodylog = string.Empty;
                using (var bodyReader = new StreamReader(context.Request.Body))
                {
                    var bodyAsText = await bodyReader.ReadToEndAsync();
                    if (string.IsNullOrWhiteSpace(bodyAsText) == false)
                    {
                        bodylog += bodyAsText;
                    }

                    var bytesToWrite = Encoding.UTF8.GetBytes(bodyAsText);
                    injectedRequestStream.Write(bytesToWrite, 0, bytesToWrite.Length);
                    injectedRequestStream.Seek(0, SeekOrigin.Begin);
                    context.Request.Body = injectedRequestStream;
                }

                var result = (string.Join("  |||  ",
                    $"[{context.TraceIdentifier}]",
                    $"REQUEST_QUERIES:{string.Join("|", context.Request.Query.Select(t => $"{t.Key}: {t.Value}"))}",
                    $"REQUEST_BODY:{ReplaceSensitiveData(bodylog)}",
                    $"EXCEPTION:{exception}"
                ));

                return (true, result);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
            finally
            {
                injectedRequestStream.Dispose();
            }
        }

        private static string ReplaceSensitiveData(string json)
        {
            if (string.IsNullOrEmpty(json))
                return json;

            json = json.ToLower();
            var propsToMask = new HashSet<string>(new[] { "password", "username", "accesskeyid", "secretaccesskey", "credentialjson", "oldpassword", "newpassword", "email", "refreshtoken" });
            var jObj = JObject.Parse(json);

            foreach (var p in jObj
                .Descendants()
                .OfType<JProperty>()
                .Where(p => propsToMask.Contains(p.Name)))
            {
                p.Value = "*****";
            }

            return jObj.JsonSerialize();
        }
    }
}
