using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_System.Helpers
{
    class Logger
    {
        private static readonly string LogFolder = Path.Combine(AppContext.BaseDirectory, "Logs");
        private static readonly object fileLock =new object();
        public static void Info(string message)
        {
            Write("INFO",message);
        }
        private static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(LogFolder);
                string filePath = Path.Combine(LogFolder, $"app-{DateTime.Now:yyyy-MM-dd}.log");

                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message} {Environment.NewLine}";

                lock (fileLock)
                {
                    File.AppendAllText(filePath, line);
                }
            }
            catch
            {

            }
        }
        public static void Error(string message, Exception? ex = null)
        {
            if (ex != null)
            {
                message = message + Environment.NewLine + ex;
            }
            Write("ERROR", message);
        }

    }
}
