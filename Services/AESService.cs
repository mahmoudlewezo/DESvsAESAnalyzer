using System;
using System.Collections.Generic;
using System.Text;


using System.Security.Cryptography;

namespace DESvsAESAnalyzer.Services
{
    public class AESService
    {
        public byte[] GenerateKey()
        {
            using Aes aes = Aes.Create();

            aes.KeySize = 256;

            aes.GenerateKey();

            return aes.Key;
        }

        public byte[] GenerateIV()
        {
            using Aes aes = Aes.Create();

            aes.GenerateIV();

            return aes.IV;
        }

        public byte[] Encrypt(byte[] plainData, byte[] key, byte[] iv)
        {
            using Aes aes = Aes.Create();

            aes.KeySize = 256;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            aes.Key = key;
            aes.IV = iv;

            using ICryptoTransform encryptor =
                aes.CreateEncryptor();

            return encryptor.TransformFinalBlock(
                plainData,
                0,
                plainData.Length
            );
        }

        public byte[] Decrypt(byte[] encryptedData, byte[] key, byte[] iv)
        {
            using Aes aes = Aes.Create();

            aes.KeySize = 256;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            aes.Key = key;
            aes.IV = iv;

            using ICryptoTransform decryptor =
                aes.CreateDecryptor();

            return decryptor.TransformFinalBlock(
                encryptedData,
                0,
                encryptedData.Length
            );
        }
    }
}

