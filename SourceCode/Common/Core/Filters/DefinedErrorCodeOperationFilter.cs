
using Core.Attributes;
using Core.Extensions;

namespace Core.Filters
{
    public class DefinedErrorCodeOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var definedErrorCodeAttr = context.MethodInfo
                .GetCustomAttributes(typeof(DefinedErrorCodeAttribute), false)
                .FirstOrDefault() as DefinedErrorCodeAttribute;

            if (definedErrorCodeAttr != null)
            {
                var codes = definedErrorCodeAttr.ErrorCodes;
                var description = "Possible error codes:\n";
                foreach (var code in codes)
                {
                    description += $"- `{EnumExtension.GenerateString(code.Key)}, {code.Key.GetDescription()}`\n";
                }

                if (operation.Responses.ContainsKey("200"))
                {
                    operation.Responses["200"].Description += "\n" + description;
                }
                else
                {
                    operation.Responses.Add("200", new OpenApiResponse { Description = description });
                }
            }
        }
    }
}
