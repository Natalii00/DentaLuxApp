using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace DentaLuxApp.Helpers
{
    public class CryptoHelper
    {
        private readonly byte[] _key;
        public CryptoHelper(byte[] key) => _key = key;

        public byte[] Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();
            using var encryptor = aes.CreateEncryptor();
            byte[] data = Encoding.UTF8.GetBytes(plainText);
            byte[] encrypted = encryptor.TransformFinalBlock(data, 0, data.Length);

            byte[] result = new byte[aes.IV.Length + encrypted.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(encrypted, 0, result, aes.IV.Length, encrypted.Length);
            return result;
        }

        public string Decrypt(byte[] cipherTextCombined)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            byte[] iv = new byte[aes.BlockSize / 8];
            byte[] encrypted = new byte[cipherTextCombined.Length - iv.Length];
            Buffer.BlockCopy(cipherTextCombined, 0, iv, 0, iv.Length);
            Buffer.BlockCopy(cipherTextCombined, iv.Length, encrypted, 0, encrypted.Length);
            aes.IV = iv;
            using var decryptor = aes.CreateDecryptor();
            byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}