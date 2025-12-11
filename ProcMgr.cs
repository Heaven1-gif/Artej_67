using System;
public class ProcMgr
{
    public int RunProcess(string command)
    {
        LogD.Log("ProcMgr", $"Executing command: '{command}'");
        return 0; 
    }

    public void KillProcess(int pid)
    {
        LogD.Log("ProcMgr", $"Attempting to kill PID {pid}...");
    }
}