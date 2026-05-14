namespace Core.Extensions
{
    public static class StringExtensions
    {
        public static int ConvertToInt(this string value)
        {
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return 0;
        }

        public static double ConvertToDouble(this string value)
        {
            if (double.TryParse(value, out double result))
            {
                return result;
            }
            return 0.0;
        }

        public static decimal ConvertToDecimal(this string? value)
        {
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result))
            {
                return result;
            }

            return 0m;
        }

        public static string JsonSerialize<T>(this T obj, bool camelCase = false) where T : class
        {
            if (obj == null)
                return null;
            if (camelCase)
            {
                return JsonConvert.SerializeObject(obj, CamelCaseSetting);
            }
            else
            {
                return JsonConvert.SerializeObject(obj, DefaultSetting);
            }
        }

        private static JsonSerializerSettings _defaultSetting;
        private static JsonSerializerSettings DefaultSetting
        {
            get
            {
                if (_defaultSetting == null)
                {
                    _defaultSetting = CreateDefaultSetting();
                }
                return _defaultSetting;
            }
        }

        private static JsonSerializerSettings _camelCaseSetting;
        private static JsonSerializerSettings CamelCaseSetting
        {
            get
            {
                if (_camelCaseSetting == null)
                {
                    _camelCaseSetting = CreateDefaultSetting();
                    _camelCaseSetting.ContractResolver = new CamelCasePropertyNamesContractResolver();
                }
                return _camelCaseSetting;
            }
        }

        private static JsonSerializerSettings CreateDefaultSetting()
        {
            var setting = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                //DefaultValueHandling = DefaultValueHandling.Ignore,
            };
            setting.Converters.Add(new CustomGuidConverter());

            return setting;
        }
    }

    public class CustomGuidConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return typeof(Guid) == objectType
                || typeof(Guid?) == objectType;
        }
        public override bool CanRead => true;
        public override bool CanWrite => false;

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            Guid? defaultValue = objectType == typeof(Guid) ? Guid.Empty : (Guid?)null;
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                    return defaultValue;
                case JsonToken.String:
                    string str = reader.Value as string;
                    if (string.IsNullOrEmpty(str))
                    {
                        return defaultValue;
                    }
                    else
                    {
                        Guid guidValue;
                        if (Guid.TryParse(str, out guidValue))
                        {
                            return guidValue;
                        }
                        else
                        {
                            return defaultValue;
                        }
                    }
                default:
                    return defaultValue;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException("Not custom implement for WriteJson Guid, use default instead");
        }
    }
}
