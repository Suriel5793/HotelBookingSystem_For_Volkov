using System;
using System.IO;

namespace Diplom.Services
{
    public static class Logger
    {
        private static readonly string LogFilePath = "log.txt";

        public static void Log(string action)
        {
            try
            {
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action}";
                File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);
            }
            catch
            {
                // Если не удалось записать в файл, просто игнорируем (чтобы программа не упала)
            }
        }
    }
}