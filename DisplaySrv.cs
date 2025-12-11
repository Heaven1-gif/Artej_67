using System;
public class DisplaySrv
{
    public void InitDisplay()
    {
        Console.WriteLine("[ OK ] Initializing Display... (Checking dependencies)");
        Thread.Sleep(300);
        if (new Random().Next(0, 10) < 1)
        {
            LogD.Log("DisplaySrv", "FATAL: Graphics driver not found or incompatible.");
            throw new Exception("Cannot start display server.");
        }
        LogD.Log("DisplaySrv", "Display server ready.");
    }
}