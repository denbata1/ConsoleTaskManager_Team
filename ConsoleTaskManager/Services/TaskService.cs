using System;
using System.Collections.Generic;
using System.Linq;
using ConsoleTaskManager.Models;

namespace ConsoleTaskManager.Services
{
    /// <summary>
    /// [VENELIN] Бизнес логика за управление на задачите.
    /// </summary>
    public class TaskService
    {
        private readonly List<TaskItem> _tasks;

        public TaskService(List<TaskItem> tasks)
        {
            _tasks = tasks ?? new List<TaskItem>();
            RebuildIds();
        }

        public IReadOnlyList<TaskItem> Tasks => _tasks;

        public void AddTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Името на задачата не може да е празно.");

            _tasks.Add(new TaskItem(title.Trim(), false));
            RebuildIds();
        }

        public bool CompleteTask(int id)
        {
            var t = _tasks.FirstOrDefault(x => x.Id == id);
            if (t == null) return false;

            t.IsCompleted = true;
            return true;
        }

        public bool DeleteTask(int id)
        {
            var t = _tasks.FirstOrDefault(x => x.Id == id);
            if (t == null) return false;

            _tasks.Remove(t);
            RebuildIds();
            return true;
        }

        public void SortByName()
        {
            _tasks.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase));
            RebuildIds();
        }

        public void SortByStatusUncompletedFirst()
        {
            // Незавършени първо, после завършени; вътре сортиране по име за по-добър UX
            _tasks.Sort((a, b) =>
            {
                int s = a.IsCompleted.CompareTo(b.IsCompleted); // false < true
                if (s != 0) return s;
                return string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase);
            });
            RebuildIds();
        }

        public void RebuildIds()
        {
            for (int i = 0; i < _tasks.Count; i++)
                _tasks[i].Id = i + 1;
        }

        public bool HasAnyTasks()
        {
            return _tasks.Count > 0;
        }
    }
}
