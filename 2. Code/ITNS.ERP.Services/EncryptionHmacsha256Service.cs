using System;
using System.Security.Cryptography;
using System.Text;


namespace ITNS.ERP.Services
{
    public interface IEncryptionHmacsha256Service
    {
        string Encryption(string secretKey, string TextToEncrypt);
        bool VerifyHMAC(string originalMessage, string secretKey, string receivedHmac);
    }
    public class EncryptionHmacsha256Service : IEncryptionHmacsha256Service
    {
        public string Encryption(string Key, string TextToEncrypt)
        {
            using (var hmacsha256 = new HMACSHA256(Encoding.UTF8.GetBytes(Key)))
            {
                byte[] hash = hmacsha256.ComputeHash(Encoding.UTF8.GetBytes(TextToEncrypt));
                return Convert.ToBase64String(hash);
            }
        }
       public bool VerifyHMAC(string originalMessage, string Key, string hmacToValidate)
        {
            string hmac = Encryption(Key, originalMessage);
            return hmac == hmacToValidate;
        }

    }
}
