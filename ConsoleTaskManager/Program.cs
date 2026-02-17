using System;
using System.IO;
using ConsoleTaskManager.Persistence;
using ConsoleTaskManager.Services;
using ConsoleTaskManager.UI;

namespace ConsoleTaskManager
{
    internal class Program
    {
        // [DENISLAV] Точка на вход и "wiring" между UI, логика и файлово съхранение.
        private static void Main(string[] args)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasks.txt");

            var storage = new FileStorage(filePath);
            var tasks = storage.Load();

            var service = new TaskService(tasks);
            var ui = new ConsoleUI(service);

            ui.Run(onExit: () =>
            {
                // Записваме задачите при изход
                storage.Save(service.Tasks);
            });
        }
    }
}
