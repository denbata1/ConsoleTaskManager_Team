using System;
using ConsoleTaskManager.Services;

namespace ConsoleTaskManager.UI
{
    /// <summary>
    /// [DENISLAV] Потребителски интерфейс: меню, цветове, визуализация и вход.
    /// </summary>
    public class ConsoleUI
    {
        private readonly TaskService _service;

        public ConsoleUI(TaskService service)
        {
            _service = service;
        }

        public void Run(Action onExit)
        {
            bool running = true;

            while (running)
            {
                DrawMenu();
                Console.Write("Избери опция: ");
                var input = Console.ReadLine();

                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        AddTaskFlow();
                        break;
                    case "2":
                        ShowTasks();
                        Pause();
                        break;
                    case "3":
                        CompleteTaskFlow();
                        break;
                    case "4":
                        DeleteTaskFlow();
                        break;
                    case "5":
                        SortMenuFlow();
                        break;
                    case "0":
                        running = false;
                        onExit?.Invoke();
                        break;
                    default:
                        WriteError("Невалидна опция. Опитай пак.");
                        break;
                }
            }
        }

        private void DrawMenu()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========================================");
            Console.WriteLine("         CONSOLE TASK MANAGER");
            Console.WriteLine("     Ученик A: Венелин | Ученик B: Денислав");
            Console.WriteLine("========================================");
            Console.ResetColor();

            Console.WriteLine("1) ➕ Добавяне на задача");
            Console.WriteLine("2) 📋 Показване на всички задачи");
            Console.WriteLine("3) ✅ Маркиране като завършена");
            Console.WriteLine("4) 🗑 Изтриване на задача");
            Console.WriteLine("5) 🔤 Сортиране");
            Console.WriteLine("0) ❌ Изход");
            Console.WriteLine();
        }

        private void AddTaskFlow()
        {
            Console.Write("Въведи име на задачата: ");
            var title = Console.ReadLine();

            try
            {
                _service.AddTask(title);
                WriteSuccess("Задачата е добавена.");
            }
            catch (Exception ex)
            {
                WriteError(ex.Message);
            }

            Pause();
        }

        private void ShowTasks()
        {
            if (!_service.HasAnyTasks())
            {
                WriteInfo("Няма добавени задачи.");
                return;
            }

            Console.WriteLine("---- Списък със задачи ----");
            foreach (var t in _service.Tasks)
            {
                if (t.IsCompleted)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{t.Id}. {t.Title} - Завършена");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{t.Id}. {t.Title} - Незавършена");
                }
                Console.ResetColor();
            }
            Console.WriteLine("---------------------------");
        }

        private void CompleteTaskFlow()
        {
            if (!_service.HasAnyTasks())
            {
                WriteInfo("Няма задачи за маркиране.");
                Pause();
                return;
            }

            ShowTasks();
            Console.WriteLine();
            int id = ReadInt("Въведи номер на задача за маркиране: ");

            bool ok = _service.CompleteTask(id);
            if (ok) WriteSuccess("Задачата е маркирана като завършена.");
            else WriteError("Няма задача с такъв номер.");

            Pause();
        }

        private void DeleteTaskFlow()
        {
            if (!_service.HasAnyTasks())
            {
                WriteInfo("Няма задачи за изтриване.");
                Pause();
                return;
            }

            ShowTasks();
            Console.WriteLine();
            int id = ReadInt("Въведи номер на задача за изтриване: ");

            bool ok = _service.DeleteTask(id);
            if (ok) WriteSuccess("Задачата е изтрита.");
            else WriteError("Няма задача с такъв номер.");

            Pause();
        }

        private void SortMenuFlow()
        {
            Console.WriteLine("Сортиране:");
            Console.WriteLine("1) По име (A–Z)");
            Console.WriteLine("2) По статус (незавършени първо)");
            Console.WriteLine("0) Назад");
            Console.WriteLine();

            Console.Write("Избери: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    _service.SortByName();
                    WriteSuccess("Сортирано по име.");
                    break;
                case "2":
                    _service.SortByStatusUncompletedFirst();
                    WriteSuccess("Сортирано по статус.");
                    break;
                case "0":
                    return;
                default:
                    WriteError("Невалидна опция.");
                    break;
            }

            Pause();
        }

        private int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();

                int value;
                if (int.TryParse(s, out value) && value > 0)
                    return value;

                WriteError("Моля въведи валиден положителен номер.");
            }
        }

        private void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисни Enter за продължение...");
            Console.ReadLine();
        }

        private void WriteSuccess(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        private void WriteError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        private void WriteInfo(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}
