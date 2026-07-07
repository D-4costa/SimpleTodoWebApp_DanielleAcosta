using System.Collections.Generic;
using SimpleTodoWebApp_DanielleAcosta.Models;

namespace SimpleTodoWebApp_DanielleAcosta.Services
{
    /// <summary>
    /// Defines the operations available for managing tasks.
    /// </summary>
    public interface ITodoService
    {
        /// <summary>
        /// Returns all tasks.
        /// </summary>
        List<TodoItem> GetAll();

        /// <summary>
        /// Returns a task by its identifier.
        /// </summary>
        TodoItem? GetById(int id);

        /// <summary>
        /// Adds a new task.
        /// </summary>
        void Add(string title);

        /// <summary>
        /// Changes the completion status of a task.
        /// </summary>
        void Toggle(int id);

        /// <summary>
        /// Deletes a task.
        /// </summary>
        void Delete(int id);

        /// <summary>
        /// Returns the number of completed tasks.
        /// </summary>
        int CountCompleted();

        /// <summary>
        /// Returns the number of pending tasks.
        /// </summary>
        int CountPending();
    }
}