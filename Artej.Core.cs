using System;
using System.Threading;
public static class ArtejCore
{
    public static void Initialize()
    {
        Console.WriteLine("Artej 67 Core booting up...");
        Thread.Sleep(500);
        Console.WriteLine("[ OK ] Kernel module loaded: Storage");
        Console.WriteLine("[ OK ] Kernel module loaded: Networking");
    }
}