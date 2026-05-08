using System;

public class AlertLogger
{
    public void OnAlertReceived(object sender, ComputerEventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[LOG - {e.Timestamp}]: {e.ComputerName} изпрати {e.AlertType}: {e.Message}");
        Console.ResetColor();
    }
}