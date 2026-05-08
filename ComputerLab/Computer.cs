using ComputerLab;
using System;
using System.Collections.Generic;

public class Computer
{
    public string Name { get; set; }
    public double TotalDiskSpace { get; set; }
    public double FreeDiskSpace { get; set; }
    public List<string> InstalledSoftware { get; set; } = new List<string>();
    public bool IsOnline { get; set; }

    // Делегати и събития
    public event EventHandler<ComputerEventArgs> LowDiskSpace;
    public event EventHandler<ComputerEventArgs> UnauthorizedSoftwareDetected;

    public void CheckDiskSpace()
    {
        double freePercentage = (FreeDiskSpace / TotalDiskSpace) * 100;
        if (freePercentage < 10)
        {
            LowDiskSpace?.Invoke(this, new ComputerEventArgs(Name,
                $"Критично малко място: {freePercentage:F2}%", "DiskAlert"));
        }
    }

    public void ScanForSoftware(List<string> forbiddenSoftware)
    {
        foreach (var sw in InstalledSoftware)
        {
            if (forbiddenSoftware.Contains(sw))
            {
                UnauthorizedSoftwareDetected?.Invoke(this, new ComputerEventArgs(Name,
                    $"Открит неразрешен софтуер: {sw}", "SecurityAlert"));
            }
        }
    }
}