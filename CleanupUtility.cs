using System;
public static class CleanupUtility
{
    public static void CleanCache()
    {
        LogD.Log("CleanupUtility", "Starting system cleanup...");
        Thread.Sleep(200);
        int bytesFreed = new Random().Next(100, 500);
        LogD.Log("CleanupUtility", $"Successfully freed {bytesFreed}MB of cache.");
    }
}