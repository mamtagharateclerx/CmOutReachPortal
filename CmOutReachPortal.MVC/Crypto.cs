using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ComplianceBL
{
    public class Crypto
    {
        private static readonly string defaultKey = "eClerx-Aware#123";

        public static string EncryptString(string stringToEncrypt, string encryptionKey)
        {
            try
            {
                string encryptionKeyReverse = ReverseString(encryptionKey);

                byte[] key = Encoding.ASCII.GetBytes(encryptionKey);
                byte[] iv = Encoding.ASCII.GetBytes(encryptionKeyReverse);

                byte[] data = Encoding.ASCII.GetBytes(stringToEncrypt);
                byte[] encryptedData = Crypto.Encrypt(data, key, iv);

                string encodedData = string.Empty;
                for (int cnt = 0; cnt < encryptedData.Length; cnt++)
                    encodedData += encryptedData[cnt].ToString("X2");
                return encodedData;
            }
            catch
            {
                return null;
            }
        }

        public static string EncryptString(string stringToEncrypt)
        {
            return EncryptString(stringToEncrypt, Crypto.defaultKey);
        }

        public static string DecryptString(string stringToDecrypt, string decryptionKey)
        {
            try
            {
                if (stringToDecrypt.Length % 16 != 0) return "";

                string decryptionKeyReverse = ReverseString(decryptionKey);

                byte[] key = Encoding.ASCII.GetBytes(decryptionKey);
                byte[] iv = Encoding.ASCII.GetBytes(decryptionKeyReverse);

                byte[] decodedData = new byte[stringToDecrypt.Length / 2];
                for (int cnt = 0; cnt < stringToDecrypt.Length; cnt += 2)
                {
                    decodedData[cnt / 2] = (byte)int.Parse(stringToDecrypt.Substring(cnt, 2), System.Globalization.NumberStyles.HexNumber);
                }
                return Encoding.ASCII.GetString(Crypto.Decrypt(decodedData, key, iv));
            }
            catch
            {
                return null;
            }
        }

        public static string DecryptString(string stringToDecrypt)
        {
            return DecryptString(stringToDecrypt, Crypto.defaultKey);
        }

        private static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (Aes algo = Aes.Create())
            {
                using (ICryptoTransform encryptor = algo.CreateEncryptor(key, iv))
                {
                    return Crypt(data, encryptor);
                }
            }
        }

        private static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (Aes algo = Aes.Create())
            {
                using (ICryptoTransform decryptor = algo.CreateDecryptor(key, iv))
                {
                    return Crypt(data, decryptor);
                }
            }
        }

        private static byte[] Crypt(byte[] data, ICryptoTransform cryptor)
        {
            var ms = new MemoryStream();
            using (Stream cs = new CryptoStream(ms, cryptor, CryptoStreamMode.Write))
            {
                cs.Write(data, 0, data.Length);
            }
            return ms.ToArray();
        }

        private static string ReverseString(string intput)
        {
            char[] chars = intput.ToCharArray();
            for (int i = 0, j = intput.Length - 1; i < j; i++, j--)
            {
                chars[i] = intput[j];
                chars[j] = intput[i];
            }
            return new string(chars);
        }
    }
}
