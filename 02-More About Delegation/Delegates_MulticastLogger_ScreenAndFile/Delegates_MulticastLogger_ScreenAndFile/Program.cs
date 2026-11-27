using System;
using System.IO;

namespace Delegates_MulticastLogger_ScreenAndFile
{
    public class Logger
    {
        public delegate void LogAction(string message);

        public LogAction OnLog;

        public void Log(string message)
        {
            OnLog?.Invoke(message);
        }
    }

    public class Program
    {
        public static void LogToScreen(string message)
        {
            Console.WriteLine("Screen: " + message);
        }

        public static void LogToFile(string message)
        {
            using (StreamWriter writer = new StreamWriter("log.txt", true))
            {
                writer.WriteLine("File: " + message);
            }
        }

        public static void Main(string[] args)
        {
            Logger logger = new Logger();

            logger.OnLog += LogToScreen;
            logger.OnLog += LogToFile;

            logger.Log("This message goes to both Screen and File.");
        }
    }
}