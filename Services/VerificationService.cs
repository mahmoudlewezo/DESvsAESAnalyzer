using System;
using System.Collections.Generic;
using System.Text;


using System.Security.Cryptography;

namespace DESvsAESAnalyzer.Services
{
    public class VerificationService
    {
        public bool VerifyFiles(byte[] original, byte[] decrypted)
        {
            byte[] originalHash = SHA256.HashData(original);

            byte[] decryptedHash = SHA256.HashData(decrypted);

            return CryptographicOperations.FixedTimeEquals(
                originalHash,
                decryptedHash
            );
        }

        public string GetFileHash(byte[] data)
        {
            byte[] hash = SHA256.HashData(data);

            return Convert.ToHexString(hash);
        }
    }
}

