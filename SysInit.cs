using System;
using System.Collections.Generic;
public class SysInit
{
    private Dictionary<string, bool> services = new Dictionary<string, bool>();

    public SysInit()
    {
        services.Add("LogD", false);
        services.Add("NetManager", false);
        services.Add("DisplaySrv", false);
        services.Add("MinimalShell", false);
    }

    public bool StartService(string name)
    {
        if (services.ContainsKey(name) && !services[name])
        {
            Console.WriteLine($"[ OK ] Starting {name}...");
            services[name] = true;
            return true;
        }
        Console.WriteLine($"[ FAIL ] Service {name} already running or not found.");
        return false;
    }
}