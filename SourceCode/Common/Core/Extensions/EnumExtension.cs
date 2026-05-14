using Common.Core.APIResponse;
using Core.EnumModels;

namespace Core.Extensions
{
    public static class EnumExtension
    {
        public static IDictionary<string, string> SHORT_CODE_MAP
        {
            get;
        } = new Dictionary<string, string>
        {
            /*maximum 10 characters*/
            { nameof(GeneralCode), "GEN" },
            { "eSytemErrorCode", "SYS" },
            { "eAccountErrorCode", "ACC" },
            { "eAccountGroupErrorCode", "ACG" },
            { "eOrganizationErrorCode", "OEC" }
        };

        public const string SUCCESS_CODE = "GEN-0";


        public static int ToInt(this Enum code) { return Convert.ToInt32(code); }

        public static string GenerateString(this Enum code)
        {
            var codeInt = Convert.ToInt32(code);

            if (codeInt == (int)GeneralCode.Success)
            {
                return SUCCESS_CODE;
            }

            var typeName = code.GetType().Name;

            if (SHORT_CODE_MAP.TryGetValue(typeName, out var shortCode))
            {
                return $"{shortCode}-{codeInt}";
            }

            shortCode = typeName.Length < 3 ? typeName.ToUpper() : typeName.Substring(0, 3).ToUpper();
            return $"{shortCode}-{codeInt}";
        }

        public static bool IsSuccessResponseCode(this string val) { return val == "GEN-0"; }

        public static bool IsSuccessCode(this Enum val) { return Convert.ToInt32(val) == (int)GeneralCode.Success; }

        public static IList<TEnum> GetEnums<TEnum>() { return Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToList(); }

        public static bool IsSuccess<TData>(this StatusResult<TData> val)
        { return val != null && val.Status.IsSuccessCode(); }

        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attr = field?.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault() as DescriptionAttribute;
            return attr?.Description ?? value.ToString();
        }
    }
}
