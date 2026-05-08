using System;

public class DatabaseService
{
    public void SaveEventToDb(object sender, ComputerEventArgs e)
    {
        // Тук би бил вашият SQL Insert код
        Console.WriteLine($"[DB]: Събитието '{e.AlertType}' за {e.ComputerName} бе успешно записано в таблица Events.");
    }
}