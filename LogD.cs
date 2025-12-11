using System;
public static class LogD
{
    public static void Log(string component, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        Console.WriteLine($"[{timestamp}] {component}: {message}");
    }
}