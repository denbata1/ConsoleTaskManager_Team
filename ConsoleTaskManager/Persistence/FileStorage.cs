using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ConsoleTaskManager.Models;

namespace ConsoleTaskManager.Persistence
{
    /// <summary>
    /// [DENISLAV] Запис/зареждане на задачите от файл.
    /// Формат: IsCompleted|Title
    /// </summary>
    public class FileStorage
    {
        private readonly string _filePath;

        public FileStorage(string filePath)
        {
            _filePath = filePath;
        }

        public List<TaskItem> Load()
        {
            var list = new List<TaskItem>();

            if (!File.Exists(_filePath))
                return list;

            var lines = File.ReadAllLines(_filePath, Encoding.UTF8);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Очакваме: 0|Купи хляб  или  1|Плати сметка
                var parts = line.Split(new[] { '|' }, 2);
                if (parts.Length != 2) continue;

                bool completed = parts[0].Trim() == "1";
                string title = parts[1].Trim();

                if (string.IsNullOrWhiteSpace(title)) continue;
                list.Add(new TaskItem(title, completed));
            }

            return list;
        }

        public void Save(IEnumerable<TaskItem> tasks)
        {
            var sb = new StringBuilder();
            foreach (var t in tasks)
            {
                sb.Append(t.IsCompleted ? "1" : "0");
                sb.Append("|");
                sb.AppendLine(t.Title ?? "");
            }

            File.WriteAllText(_filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
