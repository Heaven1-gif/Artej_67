using System;
using System.Threading.Tasks;
public class BarPanel
{
    public async Task UpdateAsync()
    {
        Console.WriteLine("\n--- Artej Bar Panel ---");
        while (true)
        {
            string time = DateTime.Now.ToString("HH:mm");
            string status = GetNetworkStatus();
            string cpu = GetCpuLoad();

            Console.Write($"[{time}] | {status} | CPU: {cpu}% | ");
            await Task.Delay(5000); 
            Console.SetCursorPosition(0, Console.CursorTop);
        }
    }
    private string GetNetworkStatus() => new Random().Next(0, 2) == 0 ? "WLAN_UP" : "LAN_DOWN";
    private string GetCpuLoad() => new Random().Next(1, 10).ToString();
}



