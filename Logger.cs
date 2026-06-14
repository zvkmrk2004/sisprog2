public static class Logger
{
    private readonly static object lockObj = new();

    public static void Log(string poruka)
    {
        lock(lockObj)
        {
            File.AppendAllText("log.txt",$"{DateTime.Now}: {poruka}\n");
        }
    }
}