using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerLab
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            // 1. Инициализация на обекти
            Computer pc1 = new Computer
            {
                Name = "Lab1-PC05",
                TotalDiskSpace = 500,
                FreeDiskSpace = 20, // Под 10%
                InstalledSoftware = new List<string> { "Visual Studio", "uTorrent", "MySQL" }
            };

            AlertLogger logger = new AlertLogger();
            DatabaseService db = new DatabaseService();

            // 2. Абониране за събития (Едно събитие -> Два слушателя)
            pc1.LowDiskSpace += logger.OnAlertReceived;
            pc1.LowDiskSpace += db.SaveEventToDb;

            pc1.UnauthorizedSoftwareDetected += logger.OnAlertReceived;
            pc1.UnauthorizedSoftwareDetected += db.SaveEventToDb;

            // 3. Симулиране на работа
            Console.WriteLine("--- Стартиране на мониторинг ---");

            // Проверка на диска - ще задейства и двете реакции
            pc1.CheckDiskSpace();

            // Проверка за неразрешен софтуер
            List<string> forbidden = new List<string> { "uTorrent", "Doom Eternal" };
            pc1.ScanForSoftware(forbidden);

            Console.WriteLine("--- Мониторингът завърши ---");
        }
    }
}
