using System;
using System.Collections.Generic;

public class Storage
{
    private Dictionary<string, string> fstab = new Dictionary<string, string>();

    public Storage()
    {
        fstab.Add("/dev/sda1", "/boot (ext4)");
        fstab.Add("/dev/sda2", "/ (btrfs)");
        fstab.Add("/dev/sda3", "/home (xfs)");
    }

    public void MountAll()
    {
        foreach (var entry in fstab)
        {
            Console.WriteLine($"[ OK ] Mounting {entry.Key} to {entry.Value.Split(' ')[0]}...");
        }
    }
}