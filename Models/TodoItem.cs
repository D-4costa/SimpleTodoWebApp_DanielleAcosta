using System;
using System.ComponentModel.DataAnnotations;

namespace SimpleTodoWebApp_DanielleAcosta.Models
{
    /// <summary>
    /// Represents a single task in the application.
    /// </summary>
    public class TodoItem
    {
        /// <summary>
        /// Unique identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Task description.
        /// </summary>
        [Required(ErrorMessage = "Please enter a task.")]
        [StringLength(100, ErrorMessage = "The task cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether the task has been been completed.
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Stores the date and time when the task was created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}