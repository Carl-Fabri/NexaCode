using TaskManagerApp.Models;
using TaskManagerApp.Repositories;
using TaskStatus = TaskManagerApp.Models.TaskStatus;

namespace TaskManagerApp
{
    class Program
    {
        static TaskRepository repo = new TaskRepository();

        static void Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("   TaskManagerApp - NexaCode Solutions    ");
            Console.WriteLine("===========================================");

            bool running = true;
            while (running)
            {
                ShowMenu();
                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        AddTaskMenu();
                        break;
                    case "2":
                        ListAllTasks();
                        break;
                    case "3":
                        GetTaskByIdMenu();
                        break;
                    case "4":
                        UpdateTaskMenu();
                        break;
                    case "5":
                        DeleteTaskMenu();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("\nSaliendo de TaskManagerApp. Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\nOpcion invalida. Por favor seleccione una opcion del 1 al 6.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n--- MENU PRINCIPAL ---");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Listar todas las tareas");
            Console.WriteLine("3. Buscar tarea por ID");
            Console.WriteLine("4. Actualizar tarea");
            Console.WriteLine("5. Eliminar tarea");
            Console.WriteLine("6. Salir");
            Console.Write("\nSeleccione una opcion: ");
        }

        static void AddTaskMenu()
        {
            Console.WriteLine("\n--- AGREGAR NUEVA TAREA ---");

            Console.Write("Titulo: ");
            string title = Console.ReadLine();

            Console.Write("Descripcion: ");
            string description = Console.ReadLine();

            Console.WriteLine("Prioridad:");
            Console.WriteLine("  1. Low");
            Console.WriteLine("  2. Medium");
            Console.WriteLine("  3. High");
            Console.Write("Seleccione prioridad: ");
            string priorityInput = Console.ReadLine();

            Priority priority = priorityInput switch
            {
                "1" => Priority.Low,
                "3" => Priority.High,
                _ => Priority.Medium
            };

            repo.AddTask(title, description, priority);
        }

        static void ListAllTasks()
        {
            Console.WriteLine("\n--- LISTA DE TAREAS ---");
            var tasks = repo.GetAllTasks();

            if (tasks.Count == 0)
            {
                Console.WriteLine("No hay tareas registradas.");
                return;
            }

            foreach (var task in tasks)
            {
                PrintTask(task);
            }
        }

        static void GetTaskByIdMenu()
        {
            Console.WriteLine("\n--- BUSCAR TAREA POR ID ---");
            Console.Write("Ingrese el ID de la tarea: ");
            string input = Console.ReadLine();

            // CODE SMELL: sin manejo de excepciones para el parse
            int id = int.Parse(input);
            var task = repo.GetTaskById(id);

            if (task == null)
            {
                Console.WriteLine("Tarea no encontrada con ID: " + id);
            }
            else
            {
                PrintTask(task);
            }
        }

        static void UpdateTaskMenu()
        {
            Console.WriteLine("\n--- ACTUALIZAR TAREA ---");
            Console.Write("Ingrese el ID de la tarea a actualizar: ");

            // CODE SMELL: sin manejo de excepciones para el parse
            int id = int.Parse(Console.ReadLine());

            var existing = repo.GetTaskById(id);
            if (existing == null)
            {
                Console.WriteLine("Tarea no encontrada con ID: " + id);
                return;
            }

            Console.Write("Nuevo titulo (actual: " + existing.Title + "): ");
            string title = Console.ReadLine();

            Console.Write("Nueva descripcion (actual: " + existing.Description + "): ");
            string description = Console.ReadLine();

            Console.WriteLine("Nuevo estado:");
            Console.WriteLine("  1. Pending");
            Console.WriteLine("  2. InProgress");
            Console.WriteLine("  3. Done");
            Console.Write("Seleccione estado: ");
            string statusInput = Console.ReadLine();

            TaskStatus status = statusInput switch
            {
                "2" => TaskStatus.InProgress,
                "3" => TaskStatus.Done,
                _ => TaskStatus.Pending
            };

            Console.WriteLine("Nueva prioridad:");
            Console.WriteLine("  1. Low");
            Console.WriteLine("  2. Medium");
            Console.WriteLine("  3. High");
            Console.Write("Seleccione prioridad: ");
            string priorityInput = Console.ReadLine();

            Priority priority = priorityInput switch
            {
                "1" => Priority.Low,
                "3" => Priority.High,
                _ => Priority.Medium
            };

            repo.UpdateTask(id, title, description, status, priority);
        }

        static void DeleteTaskMenu()
        {
            Console.WriteLine("\n--- ELIMINAR TAREA ---");
            Console.Write("Ingrese el ID de la tarea a eliminar: ");

            // CODE SMELL: sin manejo de excepciones para el parse
            int id = int.Parse(Console.ReadLine());
            repo.DeleteTask(id);
        }

        static void PrintTask(TaskItem task)
        {
            Console.WriteLine("\n[ID: " + task.Id + "] " + task.Title);
            Console.WriteLine("  Descripcion : " + task.Description);
            Console.WriteLine("  Estado      : " + task.Status);
            Console.WriteLine("  Prioridad   : " + task.Priority);
            Console.WriteLine("  Creada      : " + task.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"));
            Console.WriteLine("  ------------------------------------");
        }
    }
}
