using System;

namespace ConsoleTaskManager.Models
{
    /// <summary>
    /// Представлява една задача в To-Do списъка.
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }               // Номер (визуален индекс)
        public string Title { get; set; }         // Име на задачата
        public bool IsCompleted { get; set; }     // Статус

        public TaskItem() { }

        public TaskItem(string title, bool isCompleted = false)
        {
            Title = title ?? "";
            IsCompleted = isCompleted;
        }

        public override string ToString()
        {
            return $"{Id}. {Title} - {(IsCompleted ? "Завършена" : "Незавършена")}";
        }
    }
}
