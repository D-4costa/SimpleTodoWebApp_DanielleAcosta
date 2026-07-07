using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SimpleTodoWebApp_DanielleAcosta.Models
{
    /// <summary>
    /// Represents all the information needed by the main Todo page.
    /// It contains the list of tasks, the new task input, and summary statistics.
    /// </summary>
    public class TodoViewModel
    {
        /// <summary>
        /// List of tasks displayed on the page.
        /// </summary>
        public List<TodoItem> Tasks { get; set; } = new List<TodoItem>();

        /// <summary>
        /// Stores the title of the new task entered by the user.
        /// </summary>
        [Required(ErrorMessage = "Please enter a task.")]
        [StringLength(100, ErrorMessage = "The task cannot exceed 100 characters.")]
        public string NewTaskTitle { get; set; } = string.Empty;

        /// <summary>
        /// Number of completed tasks.
        /// </summary>
        public int CompletedTasks { get; set; }

        /// <summary>
        /// Number of pending tasks.
        /// </summary>
        public int PendingTasks { get; set; }
    }
}