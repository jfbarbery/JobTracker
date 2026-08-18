namespace JobTracker.Core
{
  class LogReader
  {
    string appDataDir;
    string jobTrackerDir;
    string logPath;
    public LogReader()
    {
        appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        jobTrackerDir = Path.Combine(appDataDir, "JobTracker");
        logPath = Path.Combine(jobTrackerDir, "joblog.jsonl");
        if (!File.Exists(logPath))
        {
            throw new FileNotFoundException("Log file not found.");
        }
    }
    public string ReadLog()
    {
        using (StreamReader sr = new StreamReader(logPath))
        {
            if (sr == null)
            {
                return "Log file not found.";
            }
            string? content = sr.ReadLine();
            if (string.IsNullOrWhiteSpace(content))
            {
                return "Log file is empty.";
            }
            return content;
        }
    }
  }
}