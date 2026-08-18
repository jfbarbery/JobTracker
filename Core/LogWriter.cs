namespace JobTracker.Core
{
  class LogWriter
  {
    string appDataDir;
    string jobTrackerDir;
    string logPath;
    public LogWriter()
    {
        appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        jobTrackerDir = Path.Combine(appDataDir, "JobTracker");
        logPath = Path.Combine(jobTrackerDir, "joblog.jsonl");
        Directory.CreateDirectory(jobTrackerDir); // ensure it exists
    }
    public void WriteLog(string message)
    {
        using (StreamWriter sw = new StreamWriter(logPath, append: true))
        {
            sw.WriteLine(message);
            sw.Flush();
        }
    }
  }
}