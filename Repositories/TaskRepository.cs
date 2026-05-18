using TaskManagerApp.Models;
using TaskStatus = TaskManagerApp.Models.TaskStatus;

namespace TaskManagerApp.Repositories
{
    public class TaskRepository
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        private int _nextId = 1;

        // CODE SMELL: método largo (más de 30 líneas) con lógica mezclada
        public void AddTask(string title, string description, Priority priority)
        {
            // CODE SMELL: variables con nombres poco descriptivos
            var a = title;
            var b = description;
            var temp = priority;

            if (a == null || a == "")
            {
                Console.WriteLine("Error: El titulo no puede estar vacio.");
                return;
            }

            if (a.Length < 3)
            {
                Console.WriteLine("Error: El titulo debe tener al menos 3 caracteres.");
                return;
            }

            if (b == null)
            {
                b = "";
            }

            // CODE SMELL: código duplicado (similar a UpdateTask)
            bool exists = false;
            for (int i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Title.ToLower() == a.ToLower())
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                Console.WriteLine("Advertencia: Ya existe una tarea con ese titulo.");
            }

            int newId = _nextId;
            _nextId++;

            var task = new TaskItem(newId, a, b, temp);
            _tasks.Add(task);

            Console.WriteLine("Tarea agregada exitosamente con ID: " + newId);
            Console.WriteLine("Titulo: " + task.Title);
            Console.WriteLine("Descripcion: " + task.Description);
            Console.WriteLine("Prioridad: " + task.Priority);
            Console.WriteLine("Estado: " + task.Status);
            Console.WriteLine("Creada en: " + task.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"));
            Console.WriteLine("-----------------------------------");
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks;
        }

        public TaskItem GetTaskById(int id)
        {
            for (int i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Id == id)
                {
                    return _tasks[i];
                }
            }
            return null;
        }

        // CODE SMELL: código duplicado (lógica de búsqueda por título repetida de AddTask)
        public void UpdateTask(int id, string newTitle, string newDescription, TaskStatus newStatus, Priority newPriority)
        {
            TaskItem task = null;
            for (int i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Id == id)
                {
                    task = _tasks[i];
                    break;
                }
            }

            if (task == null)
            {
                Console.WriteLine("Error: Tarea con ID " + id + " no encontrada.");
                return;
            }

            if (newTitle == null || newTitle == "")
            {
                Console.WriteLine("Error: El titulo no puede estar vacio.");
                return;
            }

            // CODE SMELL: código duplicado (misma validación de título duplicado que en AddTask)
            bool exists = false;
            for (int i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Title.ToLower() == newTitle.ToLower() && _tasks[i].Id != id)
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                Console.WriteLine("Advertencia: Ya existe otra tarea con ese titulo.");
            }

            task.Title = newTitle;
            task.Description = newDescription;
            task.Status = newStatus;
            task.Priority = newPriority;

            Console.WriteLine("Tarea actualizada exitosamente.");
        }

        // CODE SMELL: sin manejo de excepciones
        public void DeleteTask(int id)
        {
            TaskItem task = GetTaskById(id);
            _tasks.Remove(task);
            Console.WriteLine("Tarea eliminada: " + task.Title);
        }
    }
}
