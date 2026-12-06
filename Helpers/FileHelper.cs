using System;
using System.Collections.Generic;
using System.Text;


namespace DESvsAESAnalyzer.Helpers
{
    public class FileHelper
    {
        public byte[] ReadFile(string filePath)
        {
            return File.ReadAllBytes(filePath);
        }

        public void WriteFile(string filePath, byte[] data)
        {
            File.WriteAllBytes(filePath, data);
        }
    }
}

