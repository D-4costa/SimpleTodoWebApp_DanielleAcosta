using System;
using Microsoft.AspNetCore.Mvc;
using SimpleTodoWebApp_DanielleAcosta.Services;

namespace SimpleTodoWebApp_DanielleAcosta.Controllers
{
    /// <summary>
    /// Handles all requests related to the Todo application.
    /// </summary>
    public class TodoController : Controller
    {
        private readonly ITodoService _todoService;

        /// <summary>
        /// Initializes the controller using dependency injection.
        /// </summary>
        /// <param name="todoService">Service that manages all tasks.</param>
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        /// <summary>
        /// Displays the main page with all tasks and summary statistics.
        /// </summary>
        /// <returns>Main Todo page.</returns>
        public IActionResult Index()
        {
            var tasks = _todoService.GetAll();

            ViewBag.TotalTasks = tasks.Count;
            ViewBag.CompletedTasks = _todoService.CountCompleted();
            ViewBag.PendingTasks = _todoService.CountPending();
            ViewBag.CurrentDate = DateTime.Now.ToString("MMMM dd, yyyy");

            return View(tasks);
        }

        /// <summary>
        /// Adds a new task to the list.
        /// </summary>
        /// <param name="title">Task title entered by the user.</param>
        /// <returns>Redirects back to the main page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "Please enter a task before adding it.";
                return RedirectToAction(nameof(Index));
            }

            _todoService.Add(title);

            TempData["Success"] = "Task added successfully.";

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Toggles the completion status of a task.
        /// </summary>
        /// <param name="id">Task identifier.</param>
        /// <returns>Redirects back to the main page.</returns>
        public IActionResult Toggle(int id)
        {
            var task = _todoService.GetById(id);

            if (task == null)
            {
                TempData["Error"] = "The selected task could not be found.";
                return RedirectToAction(nameof(Index));
            }

            _todoService.Toggle(id);

            TempData["Success"] = "Task status updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Deletes a task.
        /// </summary>
        /// <param name="id">Task identifier.</param>
        /// <returns>Redirects back to the main page.</returns>
        public IActionResult Delete(int id)
        {
            var task = _todoService.GetById(id);

            if (task == null)
            {
                TempData["Error"] = "The selected task could not be found.";
                return RedirectToAction(nameof(Index));
            }

            _todoService.Delete(id);

            TempData["Success"] = "Task deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}