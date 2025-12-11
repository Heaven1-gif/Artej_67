using System;
public class Monitor
{
    public void DisplayUsage()
    {
        int cpu = new Random().Next(10, 80);
        int ram = new Random().Next(50, 950);
        
        Console.WriteLine("\n--- System Monitor ---");
        Console.WriteLine($"CPU: {cpu}% | RAM: {ram}MB used | Processes: {new Random().Next(30, 80)}");
    }
}