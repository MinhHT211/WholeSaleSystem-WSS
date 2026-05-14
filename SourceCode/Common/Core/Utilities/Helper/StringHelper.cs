
namespace Core.Utilities.Helper
{
    public static class StringHelper
    {
        public static string Policy_Prefix = "WSSRole_";

        public static string FirstCharToUpper(this string input)
        {
            if (input is null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length == 0)
            {
                throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input));
            }

            return char.ToUpperInvariant(input[0]) + input.Substring(1);
        }

        public static string ConvertEnumToString(this string input)
        {
            if (input is null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length == 0)
            {
                throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input));
            }

            return char.ToUpperInvariant(input[0]) + input.Substring(1).Replace('_', ' ');
        }


        public static string MergeEnumToString(string first, string second)
        { return string.Format("{0}_{1}", first.ToUpper(), second.ToUpper()).Replace(' ', '_'); }

        public static string GeneratePolicy(string sysFunction, string permission)
        {
            return string.Format(
                "{0}{1}{2}{3}{4}",
                Policy_Prefix,
                SymbolDefault.PolicySplitArray,
                sysFunction,
                SymbolDefault.PolicySplitArray,
                permission);
        }


        //----------------------------------------------------------------------------
        //      Static functions that used to generate special folder/file
        //----------------------------------------------------------------------------
        public static string GenerateHistoryFolder(string rootPath, long targetInfoId, DateTime processingDate)
        {
            return string.Format(
                "{0}\\{1}\\{2}\\{3}\\{4}.log",
                rootPath,
                targetInfoId.ToString(),
                processingDate.Year.ToString("D4"),
                processingDate.Month.ToString("D2"),
                processingDate.ToString("yyyyMMdd"));
        }

        //----------------------------------------------------------------------------
        //      Static functions that used to parse Sealite message
        //----------------------------------------------------------------------------
        private static Char ConvertToChar(String value)
        {
            int result = 0;

            foreach (Char ch in value)
            {
                result = result * 2 + ch - '0';
            }

            return (Char)result;
        }

        public static string BitsToChar(string value)
        {
            if (String.IsNullOrEmpty(value))
            {
                return value;
            }

            StringBuilder Sb = new StringBuilder();

            for (int i = 0; i < value.Length / 8; ++i)
            {
                Sb.Append(ConvertToChar(value.Substring(8 * i, 8)));
            }

            return Sb.ToString();
        }

        public static byte ASCIItoHex(int Input)
        {
            if ((Input >= 0x30) && (Input <= 0x39))
            {
                return (byte)(Input - 0x30);
            }
            if ((Input >= 0x41) && (Input <= 70))
            {
                return (byte)(Input - 0x37);
            }
            if ((Input >= 0x61) && (Input <= 0x66))
            {
                return (byte)(Input - 0x57);
            }
            return (byte)(Input & 15);
        }

        public static void ToByte_FromHexString(string Text, ref int num)
        {
            for (int i = 0; i < Text.Length; i++)
            {
                if (Text[i] != ' ')
                {
                    num = num << 4;
                    if ((Text[i] >= '0') & (Text[i] <= '9'))
                    {
                        num += Text[i] - '0';
                    }
                    if ((Text[i] >= 'A') & (Text[i] <= 'F'))
                    {
                        num += Text[i] - '7';
                    }
                    if ((Text[i] >= 'a') & (Text[i] <= 'f'))
                    {
                        num += Text[i] - 'W';
                    }
                    if (Text[i] < '0')
                    {
                        return;
                    }
                    if ((Text[i] > '9') && (Text[i] < 'A'))
                    {
                        return;
                    }
                    if ((Text[i] > 'F') && (Text[i] < 'a'))
                    {
                        return;
                    }
                    if (Text[i] > 'f')
                    {
                        return;
                    }
                }
            }
            if (num > 0xff)
            {
                return;
            }
        }

        public static void ToInteger_FromDecimalString(string Text, ref int num)
        {
            for (int i = 0; i < Text.Length; i++)
            {
                if (Text[i] != ' ')
                {
                    num *= 10;
                    if ((Text[i] >= '0') & (Text[i] <= '9'))
                    {
                        num += Text[i] - '0';
                    }
                    if (Text[i] < '0')
                    {
                        return;
                    }
                    if (Text[i] > '9')
                    {
                        return;
                    }
                }
            }
        }

        public static void ToInteger_FromHexString(string Text, ref int num)
        {
            for (int i = 0; i < Text.Length; i++)
            {
                if (Text[i] != ' ')
                {
                    num = num << 4;
                    if ((Text[i] >= '0') & (Text[i] <= '9'))
                    {
                        num += Text[i] - '0';
                    }
                    if ((Text[i] >= 'A') & (Text[i] <= 'F'))
                    {
                        num += Text[i] - '7';
                    }
                    if ((Text[i] >= 'a') & (Text[i] <= 'f'))
                    {
                        num += Text[i] - 'W';
                    }
                    if (Text[i] < '0')
                    {
                        num = 0;
                        return;
                    }
                    if ((Text[i] > '9') && (Text[i] < 'A'))
                    {
                        num = 0;
                        return;
                    }
                    if ((Text[i] > 'F') && (Text[i] < 'a'))
                    {
                        num = 0;
                        return;
                    }
                    if (Text[i] > 'f')
                    {
                        num = 0;
                        return;
                    }
                }
            }
        }

        public static bool IsBase64String(string? base64)
        {
            if (base64 == null)
            {
                return false;
            }

            base64 = base64.Trim();
            return (base64.Length % 4 == 0) && Regex.IsMatch(base64, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
        }

        public static string CreateMd5(this string input, string option = "X2")
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.Default.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            var sb = new StringBuilder();
            for (var i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString(option));
            }

            return sb.ToString();
        }
    }
}
