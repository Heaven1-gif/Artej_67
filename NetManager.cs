using System;
public class NetManager
{
    public void ConfigureInterface(string iface, string mode)
    {
        if (mode.ToLower() == "dhcp")
        {
            LogD.Log("NetManager", $"Configuring {iface} via DHCP...");
            if (new Random().Next(0, 5) == 0) 
            {
                LogD.Log("NetManager", $"ERROR: Failed to acquire IP for {iface}. Check config.");
            }
            else
            {
                LogD.Log("NetManager", $"Interface {iface} is UP.");
            }
        }
    }
}