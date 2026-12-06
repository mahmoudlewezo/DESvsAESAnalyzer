using System;
using System.Collections.Generic;
using System.Text;


using System.Security.Cryptography;

namespace DESvsAESAnalyzer.Services
{
    public class DESService
    {
        public byte[] GenerateKey()
        {
            using DES des = DES.Create();

            des.GenerateKey();

            return des.Key;
        }

        public byte[] GenerateIV()
        {
            using DES des = DES.Create();

            des.GenerateIV();

            return des.IV;
        }

        public byte[] Encrypt(
            byte[] plainData,
            byte[] key,
            byte[] iv)
        {
            using DES des = DES.Create();

            des.Mode = CipherMode.CBC;
            des.Padding = PaddingMode.PKCS7;

            des.Key = key;
            des.IV = iv;

            using ICryptoTransform encryptor =
                des.CreateEncryptor();

            return encryptor.TransformFinalBlock(
                plainData,
                0,
                plainData.Length
            );
        }

        public byte[] Decrypt(
            byte[] encryptedData,
            byte[] key,
            byte[] iv)
        {
            using DES des = DES.Create();

            des.Mode = CipherMode.CBC;
            des.Padding = PaddingMode.PKCS7;

            des.Key = key;
            des.IV = iv;

            using ICryptoTransform decryptor =
                des.CreateDecryptor();

            return decryptor.TransformFinalBlock(
                encryptedData,
                0,
                encryptedData.Length
            );
        }
    }
}

