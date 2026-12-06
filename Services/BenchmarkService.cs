

using System.Diagnostics;
using System.Security.Cryptography;
using DESvsAESAnalyzer.Models;

namespace DESvsAESAnalyzer.Services
{
    public class BenchmarkService
    {
        private readonly AESService _aes = new();
        private readonly DESService _des = new();
        private readonly VerificationService _verification = new();

        private const int TestRuns = 10;

        public List<BenchmarkResult> RunAllTests()
        {
            int[] fileSizes =
            {
                10 * 1024,
                100 * 1024,
                1024 * 1024,
                10 * 1024 * 1024
            };

            List<BenchmarkResult> results = new();

            foreach (int size in fileSizes)
            {
                byte[] data = new byte[size];

                RandomNumberGenerator.Fill(data);

                // Warm-up: excluded from measurements
                RunSingleTest("AES", data);
                RunSingleTest("DES", data);

                List<double> aesEncryptionTimes = new();
                List<double> aesDecryptionTimes = new();

                List<double> desEncryptionTimes = new();
                List<double> desDecryptionTimes = new();

                long aesEncryptedSize = 0;
                long desEncryptedSize = 0;

                bool aesVerified = true;
                bool desVerified = true;

                // Run 10 tests with alternating order
                for (int i = 0; i < TestRuns; i++)
                {
                    if (i % 2 == 0)
                    {
                        var aesResult = RunSingleTest("AES", data);
                        var desResult = RunSingleTest("DES", data);

                        aesEncryptionTimes.Add(aesResult.EncryptionMs);
                        aesDecryptionTimes.Add(aesResult.DecryptionMs);
                        aesEncryptedSize = aesResult.EncryptedSize;
                        aesVerified &= aesResult.Verified;

                        desEncryptionTimes.Add(desResult.EncryptionMs);
                        desDecryptionTimes.Add(desResult.DecryptionMs);
                        desEncryptedSize = desResult.EncryptedSize;
                        desVerified &= desResult.Verified;
                    }
                    else
                    {
                        var desResult = RunSingleTest("DES", data);
                        var aesResult = RunSingleTest("AES", data);

                        desEncryptionTimes.Add(desResult.EncryptionMs);
                        desDecryptionTimes.Add(desResult.DecryptionMs);
                        desEncryptedSize = desResult.EncryptedSize;
                        desVerified &= desResult.Verified;

                        aesEncryptionTimes.Add(aesResult.EncryptionMs);
                        aesDecryptionTimes.Add(aesResult.DecryptionMs);
                        aesEncryptedSize = aesResult.EncryptedSize;
                        aesVerified &= aesResult.Verified;
                    }
                }

                results.Add(CreateResult(
                    "AES",
                    size,
                    aesEncryptedSize,
                    aesEncryptionTimes,
                    aesDecryptionTimes,
                    aesVerified
                ));

                results.Add(CreateResult(
                    "DES",
                    size,
                    desEncryptedSize,
                    desEncryptionTimes,
                    desDecryptionTimes,
                    desVerified
                ));
            }

            return results;
        }

        private (double EncryptionMs, double DecryptionMs,
            long EncryptedSize, bool Verified)
            RunSingleTest(string algorithm, byte[] originalData)
        {
            byte[] key;
            byte[] iv;

            if (algorithm == "AES")
            {
                key = _aes.GenerateKey();
                iv = _aes.GenerateIV();
            }
            else
            {
                key = _des.GenerateKey();
                iv = _des.GenerateIV();
            }

            // Encryption measurement
            Stopwatch encryptionWatch = Stopwatch.StartNew();

            byte[] encryptedData = algorithm == "AES"
                ? _aes.Encrypt(originalData, key, iv)
                : _des.Encrypt(originalData, key, iv);

            encryptionWatch.Stop();

            // Decryption measurement
            Stopwatch decryptionWatch = Stopwatch.StartNew();

            byte[] decryptedData = algorithm == "AES"
                ? _aes.Decrypt(encryptedData, key, iv)
                : _des.Decrypt(encryptedData, key, iv);

            decryptionWatch.Stop();

            // Verify outside the measured time
            bool verified = _verification.VerifyFiles(
                originalData,
                decryptedData
            );

            return (
                encryptionWatch.Elapsed.TotalMilliseconds,
                decryptionWatch.Elapsed.TotalMilliseconds,
                encryptedData.Length,
                verified
            );
        }

        private BenchmarkResult CreateResult(
            string algorithm,
            int originalSize,
            long encryptedSize,
            List<double> encryptionTimes,
            List<double> decryptionTimes,
            bool verified)
        {
            double averageEncryption = encryptionTimes.Average();
            double averageDecryption = decryptionTimes.Average();

            double fileSizeMB =
                originalSize / (1024.0 * 1024.0);

            double throughput = averageEncryption > 0
                ? fileSizeMB / (averageEncryption / 1000.0)
                : 0;

            return new BenchmarkResult
            {
                Algorithm = algorithm,
                FileSize = GetSizeLabel(originalSize),
                OriginalSizeBytes = originalSize,
                EncryptedSizeBytes = encryptedSize,
                EncryptionTimeMs = averageEncryption,
                DecryptionTimeMs = averageDecryption,
                ThroughputMBps = throughput,
                IsVerified = verified
            };
        }

        private string GetSizeLabel(long bytes)
        {
            if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:0} KB";

            return $"{bytes / (1024.0 * 1024.0):0} MB";
        }
    }
}

