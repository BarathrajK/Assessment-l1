using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Models;
using TaskManagementSystem.Services;
using TaskStatus = TaskManagementSystem.Models.TaskStatus;

namespace TaskManagementSystem.Controllers
{
    public class TaskController : Controller
    {
        private readonly TaskService _taskService;

        public TaskController(TaskService taskService)
        {
            _taskService = taskService;
        }

        private bool IsAuthenticated => HttpContext.Session.GetString("User") != null;

        public IActionResult Index(string? search, TaskStatus? statusFilter, TaskPriority? priorityFilter, string? sortBy, string? sortOrder)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            var tasks = _taskService.SearchTasks(search, statusFilter, priorityFilter, sortBy, sortOrder);

            ViewBag.TotalTasks = _taskService.GetTotalTasks();
            ViewBag.CompletedTasks = _taskService.GetCompletedTasks();
            ViewBag.PendingTasks = _taskService.GetPendingTasks();
            ViewBag.InProgressTasks = _taskService.GetInProgressTasks();
            ViewBag.Search = search;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.PriorityFilter = priorityFilter;
            ViewBag.SortBy = sortBy ?? "date";
            ViewBag.SortOrder = sortOrder ?? "desc";
            ViewBag.CurrentUser = HttpContext.Session.GetString("User");

            return View(tasks);
        }

        public IActionResult Details(int id)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            var task = _taskService.GetTaskById(id);
            if (task == null)
                return NotFound();
            return View(task);
        }

        public IActionResult Create()
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskItem task)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                _taskService.AddTask(task);
                TempData["SuccessMessage"] = "Task created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        public IActionResult Edit(int id)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            var task = _taskService.GetTaskById(id);
            if (task == null)
                return NotFound();
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TaskItem task)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            if (id != task.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _taskService.UpdateTask(task);
                TempData["SuccessMessage"] = "Task updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, TaskStatus status)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            _taskService.UpdateStatus(id, status);
            TempData["SuccessMessage"] = "Status updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!IsAuthenticated)
                return RedirectToAction("Login", "Auth");

            _taskService.DeleteTask(id);
            TempData["SuccessMessage"] = "Task deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
