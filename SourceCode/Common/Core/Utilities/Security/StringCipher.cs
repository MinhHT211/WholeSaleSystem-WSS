namespace Common.Core.Utilities.Security
{
    public class StringCipher
    {
        public static string EncryptString(
            string plainText,
            string key = "Leus Logistics Company")
        {
            var AES = new RijndaelManaged();
            var hashAES = new MD5CryptoServiceProvider();

            string output = string.Empty;

            var arrHash = new byte[32];
            var arrHashTmp = hashAES.ComputeHash(ASCIIEncoding.ASCII.GetBytes(key));
            Array.Copy(arrHashTmp, 0, arrHash, 0, 16);
            Array.Copy(arrHashTmp, 0, arrHash, 15, 16);

            AES.Key = arrHash;
            AES.Mode = CipherMode.ECB;

            ICryptoTransform encryptor = AES.CreateEncryptor();
            var buffer = ASCIIEncoding.ASCII.GetBytes(plainText);
            output = Convert.ToBase64String(encryptor.TransformFinalBlock(buffer, 0, buffer.Length));


            return output;
        }

        public static string DecryptString(
            string cipherText,
            string key = "Leus Logistics Company")
        {
            var AES = new RijndaelManaged();
            var hashAES = new MD5CryptoServiceProvider();

            string output = string.Empty;

            var arrHash = new byte[32];
            var arrHashTmp = hashAES.ComputeHash(ASCIIEncoding.ASCII.GetBytes(key));
            Array.Copy(arrHashTmp, 0, arrHash, 0, 16);
            Array.Copy(arrHashTmp, 0, arrHash, 15, 16);

            AES.Key = arrHash;
            AES.Mode = CipherMode.ECB;

            ICryptoTransform decryptor = AES.CreateDecryptor();
            var buffer = Convert.FromBase64String(cipherText);
            output = ASCIIEncoding.ASCII.GetString(decryptor.TransformFinalBlock(buffer, 0, buffer.Length));

            return output;
        }
    }
}
