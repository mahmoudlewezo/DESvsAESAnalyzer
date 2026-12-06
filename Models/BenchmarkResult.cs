using System;
using System.Collections.Generic;
using System.Text;


namespace DESvsAESAnalyzer.Models
{
    public class BenchmarkResult
    {
        public string Algorithm { get; set; } = "";

        public string FileSize { get; set; } = "";

        public long OriginalSizeBytes { get; set; }

        public long EncryptedSizeBytes { get; set; }

        public double EncryptionTimeMs { get; set; }

        public double DecryptionTimeMs { get; set; }

        public double ThroughputMBps { get; set; }

        public bool IsVerified { get; set; }
    }
}

