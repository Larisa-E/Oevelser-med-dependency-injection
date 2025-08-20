using System;
using System.IO;

namespace _1_Logger_med_Dependency_Injection
{
    public class FileLogger : ILogger
    {
        // The file path ("log.txt") is directly written into the class as a fixed value
        // If you want to log to a different file, you must change the code
        // The class is not flexible or configurable from the outside
        private readonly string _filePath = "log.txt";

        public void Log(string message)
        {
            File.AppendAllText(_filePath, $"[File] {message}{Environment.NewLine}");
        }
    }
}
