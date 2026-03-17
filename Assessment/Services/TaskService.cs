using System.Text.Json;
using TaskManagementSystem.Models;
using TaskStatus = TaskManagementSystem.Models.TaskStatus;

namespace TaskManagementSystem.Services
{
    public class TaskService
    {
        private readonly string _filePath;
        private List<TaskItem> _tasks;
        private int _nextId;

        public TaskService()
        {
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "tasks.json");
            _tasks = new List<TaskItem>();
            LoadTasks();
        }

        private void LoadTasks()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
                _nextId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
            }
            else
            {
                _tasks = new List<TaskItem>();
                _nextId = 1;
                SaveTasks();
            }
        }

        private void SaveTasks()
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory!);

            var json = JsonSerializer.Serialize(_tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks.ToList();
        }

        public TaskItem? GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void AddTask(TaskItem task)
        {
            task.Id = _nextId++;
            task.CreatedDate = DateTime.Now;
            _tasks.Add(task);
            SaveTasks();
        }

        public void UpdateTask(TaskItem task)
        {
            var existing = GetTaskById(task.Id);
            if (existing != null)
            {
                existing.Title = task.Title;
                existing.Description = task.Description;
                existing.Status = task.Status;
                existing.Priority = task.Priority;
                SaveTasks();
            }
        }

        public void DeleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                _tasks.Remove(task);
                SaveTasks();
            }
        }

        public void UpdateStatus(int id, TaskStatus status)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                task.Status = status;
                SaveTasks();
            }
        }

        public int GetTotalTasks() => _tasks.Count;
        public int GetCompletedTasks() => _tasks.Count(t => t.Status == TaskStatus.Done);
        public int GetPendingTasks() => _tasks.Count(t => t.Status == TaskStatus.ToDo);
        public int GetInProgressTasks() => _tasks.Count(t => t.Status == TaskStatus.InProgress);

        public List<TaskItem> SearchTasks(string? search, TaskStatus? statusFilter, TaskPriority? priorityFilter, string? sortBy, string? sortOrder)
        {
            var tasks = _tasks.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
                tasks = tasks.Where(t => t.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (statusFilter.HasValue)
                tasks = tasks.Where(t => t.Status == statusFilter.Value);

            if (priorityFilter.HasValue)
                tasks = tasks.Where(t => t.Priority == priorityFilter.Value);

            tasks = sortBy switch
            {
                "priority" => sortOrder == "desc" ? tasks.OrderByDescending(t => t.Priority) : tasks.OrderBy(t => t.Priority),
                "date" => sortOrder == "asc" ? tasks.OrderBy(t => t.CreatedDate) : tasks.OrderByDescending(t => t.CreatedDate),
                _ => tasks.OrderByDescending(t => t.CreatedDate)
            };

            return tasks.ToList();
        }
    }
}
