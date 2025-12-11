using System;
public static class ConfigLoader
{
    public static string GetConfigPath(string componentName)
    {
        string basePath = Environment.GetEnvironmentVariable("ARTEJ_CONFIG") ?? "/etc/artej/";
        return System.IO.Path.Combine(basePath, componentName + ".conf");
    }

    public static string Load(string componentName)
    {
        string path = GetConfigPath(componentName);
        if (System.IO.File.Exists(path))
        {
            LogD.Log("ConfigLoader", $"Loaded configuration for {componentName} from {path}");
            return System.IO.File.ReadAllText(path);
        }
        LogD.Log("ConfigLoader", $"WARNING: Configuration for {componentName} not found at {path}");
        return string.Empty; 
    }
}