using JobTracker.Core;

namespace JobTracker.Core
{
    class Index
    {
        public static void Main(string[] args)
        {
            // Example usage of LogWriter and LogReader
            LogWriter lw = new LogWriter();
            LogReader lr = new LogReader();
            lw.WriteLog("This is a log message.");
            string logContent = lr.ReadLog();
            Console.WriteLine(logContent);
        }
    }
}