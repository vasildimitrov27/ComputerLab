using System;

public class ComputerEventArgs : EventArgs
{
    public string ComputerName { get; set; }
    public string Message { get; set; }
    public DateTime Timestamp { get; set; }
    public string AlertType { get; set; }

    public ComputerEventArgs(string name, string message, string type)
    {
        ComputerName = name;
        Message = message;
        Timestamp = DateTime.Now;
        AlertType = type;
    }
}