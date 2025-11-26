using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace SpotifyEditor.Helpers
{
    public class CryptSettings
    {

    }


    // AES - GCM
    public class TransferCrypt
    {

        public record EncryptedData(
            string CipherTextBase64,
            string NonceBase64,
            string TagBase64,
            string SaltBase64
        );

        public static EncryptedData TransferEncryption(string plainText, string password)
        {

            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Text cannot be empty.");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.");

            byte[]  salt = RandomNumberGenerator.GetBytes(16);
            byte[]  nonce = RandomNumberGenerator.GetBytes(12);
            byte[] cipherBytes = new byte[Encoding.UTF8.GetBytes(plainText).Length];
            byte[] tag = new byte[16];

            using var kdf = new Rfc2898DeriveBytes(password, salt, 200_000, HashAlgorithmName.SHA256);
            byte[]  key = kdf.GetBytes(32);


            
            using (var aes = new AesGcm(key))
            {
                aes.Encrypt(nonce, Encoding.UTF8.GetBytes(plainText), cipherBytes, tag);
            }

            Array.Clear(key);
       



            return new EncryptedData(
                Convert.ToBase64String(cipherBytes),
                Convert.ToBase64String(nonce),
                Convert.ToBase64String(tag),
                Convert.ToBase64String(salt)
            );

        }


        public static Dictionary<string,string> TransferDecryption(EncryptedData encryptedData, string password)
        {

            if (encryptedData is null)
                throw new ArgumentNullException(nameof(encryptedData));
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.");


            byte[] salt = Convert.FromBase64String(encryptedData.SaltBase64);

            using var kdf = new Rfc2898DeriveBytes(password, salt, 200_000, HashAlgorithmName.SHA256);
            byte[] key = kdf.GetBytes(32);

            byte[] cipherBytes = Convert.FromBase64String(encryptedData.CipherTextBase64);
            byte[] nonce = Convert.FromBase64String(encryptedData.NonceBase64);
            byte[] tag = Convert.FromBase64String(encryptedData.TagBase64);

            byte[] plainBytes = new byte[cipherBytes.Length];

    
            using (var aes = new AesGcm(key))
            {
                aes.Decrypt(nonce, cipherBytes, tag, plainBytes);
            }

            Array.Clear(key);
            var plainStr = Encoding.UTF8.GetString(plainBytes);
            var dict = JsonSerializer.Deserialize<Dictionary<string,string>>(plainStr);

            return dict;
        }

    }


    // DPAPI 
    public static class LocalCrypt
    {
        public static string LocalEncription(string rawData)
        {
            if(string.IsNullOrEmpty(rawData)) throw new ArgumentNullException(nameof(rawData));

            byte[] byteData = System.Text.Encoding.UTF8.GetBytes(rawData);

            try
            {

                byte[] encrypted = ProtectedData.Protect(byteData, null, DataProtectionScope.CurrentUser);
                string encryptedBase64 = Convert.ToBase64String(encrypted);
                return encryptedBase64;
            }
            catch (CryptographicException ex)
            {
                throw new InvalidOperationException("Encryption failed", ex);
            }



          
        }


        public static string LocalDecryption(string encData) {

            if (encData == null) throw new ArgumentNullException(nameof(encData));

            var encByteData = Convert.FromBase64String(encData);

            byte[] byteData = ProtectedData.Unprotect(encByteData, null, DataProtectionScope.CurrentUser);
            string rawData = System.Text.Encoding.UTF8.GetString(byteData);
            return rawData;
        }

    }
}
