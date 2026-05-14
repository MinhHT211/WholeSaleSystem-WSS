namespace Core.Attributes
{
    public class DefinedErrorCodeAttribute : Attribute
    {
        public IDictionary<Enum, string> ErrorCodes { get; set; }

        public DefinedErrorCodeAttribute(params object[] errorCodes)
        {
            if (ErrorCodes == null)
            {
                ErrorCodes = new Dictionary<Enum, string>();
            }
            foreach (var item in errorCodes)
            {
                var enumCode = (Enum)item;
                if (!ErrorCodes.ContainsKey(enumCode))
                {
                    ErrorCodes.TryAdd(enumCode, string.Empty);
                }
            }
        }

        public DefinedErrorCodeAttribute(object errorCode, string message)
        {
            if (ErrorCodes == null)
            {
                ErrorCodes = new Dictionary<Enum, string>();
            }

            var enumCode = (Enum)errorCode;
            if (!ErrorCodes.ContainsKey(enumCode))
            {
                ErrorCodes.TryAdd(enumCode, message);
            }
        }

    }
}
