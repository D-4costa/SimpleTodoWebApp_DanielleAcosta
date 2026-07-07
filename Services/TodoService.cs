using System;
using System.Collections.Generic;
using System.Linq;
using SimpleTodoWebApp_DanielleAcosta.Models;

namespace SimpleTodoWebApp_DanielleAcosta.Services
{
    /// <summary>
    /// Stores and manages tasks in memory.
    /// This service acts as a temporary data source while the application is running.
    /// </summary>
    public class TodoService : ITodoService
    {
        // Internal collection that stores all tasks.
        private readonly List<TodoItem> _tasks;

        // Keeps track of the next available identifier.
        private int _nextId;

        /// <summary>
        /// Initializes the service with a few sample tasks.
        /// </summary>
        public TodoService()
        {
            _tasks = new List<TodoItem>
            {
                new TodoItem
                {
                    Id = 1,
                    Title = "Watch the ASP.NET MVC introduction",
                    IsCompleted = true,
                    CreatedDate = DateTime.Now.AddDays(-3)
                },

                new TodoItem
                {
                    Id = 2,
                    Title = "Create the Todo project",
                    IsCompleted = false,
                    CreatedDate = DateTime.Now.AddDays(-2)
                },

                new TodoItem
                {
                    Id = 3,
                    Title = "Record the demonstration video",
                    IsCompleted = false,
                    CreatedDate = DateTime.Now.AddDays(-1)
                }
            };

            _nextId = 4;
        }

        /// <summary>
        /// Returns all tasks ordered by completion status.
        /// Pending tasks appear before completed tasks.
        /// </summary>
        public List<TodoItem> GetAll()
        {
            return _tasks
                .OrderBy(task => task.IsCompleted)
                .ThenBy(task => task.CreatedDate)
                .ToList();
        }

        /// <summary>
        /// Finds a task using its unique identifier.
        /// </summary>
        public TodoItem? GetById(int id)
        {
            return _tasks.FirstOrDefault(task => task.Id == id);
        }

        /// <summary>
        /// Adds a new task to the list.
        /// Empty or whitespace-only values are ignored.
        /// </summary>
        public void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return;
            }

            var newTask = new TodoItem
            {
                Id = _nextId++,
                Title = title.Trim(),
                IsCompleted = false,
                CreatedDate = DateTime.Now
            };

            _tasks.Add(newTask);
        }

        /// <summary>
        /// Changes the completion status of a task.
        /// </summary>
        public void Toggle(int id)
        {
            var task = GetById(id);

            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }

        /// <summary>
        /// Removes a task from the list.
        /// </summary>
        public void Delete(int id)
        {
            var task = GetById(id);

            if (task != null)
            {
                _tasks.Remove(task);
            }
        }

        /// <summary>
        /// Counts completed tasks.
        /// </summary>
        public int CountCompleted()
        {
            return _tasks.Count(task => task.IsCompleted);
        }

        /// <summary>
        /// Counts pending tasks.
        /// </summary>
        public int CountPending()
        {
            return _tasks.Count(task => !task.IsCompleted);
        }
    }
}