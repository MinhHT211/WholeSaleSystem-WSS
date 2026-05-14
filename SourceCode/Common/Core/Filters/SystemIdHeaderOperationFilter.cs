namespace Core.Filters
{
    public class SystemIdHeaderOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasAuthorize = context.MethodInfo.DeclaringType?
                .GetCustomAttributes(typeof(AuthorizeAttribute), true).Any() ==
                true ||
                context.MethodInfo.GetCustomAttributes(typeof(AuthorizeAttribute), true).Any();

            var hasAllowAnonymous = context.MethodInfo.GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any();

            if (hasAuthorize && !hasAllowAnonymous)
            {
                operation.Parameters ??= new List<IOpenApiParameter>();

                operation.Parameters
                    .Add(
                        new OpenApiParameter
                        {
                            Name = "X-System-Id",
                            In = ParameterLocation.Header,
                            Required = false,
                            Description = "System ID for access validation",
                            Schema =
                                new OpenApiSchema
                                {
                                    Type = JsonSchemaType.String,
                                    Default = System.Text.Json.Nodes.JsonValue.Create("1")
                                }
                        });
            }
        }
    }
}