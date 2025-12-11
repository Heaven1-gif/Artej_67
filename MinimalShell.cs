using System;
public class MinimalShell
{
    public void Run()
    {
        Console.WriteLine("\nArtej 67 Minimal Shell. Type 'help' or 'exit'.");
        while (true)
        {
            Console.Write("artej@artej-pc $ ");
            string input = Console.ReadLine();
            if (input.ToLower() == "exit") break;

            if (input.StartsWith("run "))
            {
                new ProcMgr().RunProcess(input.Substring(4));
            }
            else if (input.ToLower() == "help")
            {
                Console.WriteLine("Available commands: run <command>, logout, startwm");
                Console.WriteLine("Hint: use 'run python SetupTool.py' to configure the system.");
            }
        }
    }
}