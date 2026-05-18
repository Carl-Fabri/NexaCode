# TaskManagerApp

**Empresa:** NexaCode Solutions  
**Tecnología:** C# / .NET 10  
**Tipo:** Aplicación de consola

## Descripción

TaskManagerApp es una aplicación de consola para gestión de tareas desarrollada por NexaCode Solutions. Permite a los usuarios crear, consultar, actualizar y eliminar tareas desde una interfaz de texto interactiva.

## Características

- Crear tareas con título, descripción y prioridad
- Listar todas las tareas registradas
- Buscar tarea por ID
- Actualizar estado, título, descripción y prioridad de una tarea
- Eliminar tareas existentes

## Estructura del proyecto

```
TaskManagerApp/
├── Models/
│   └── Task.cs              # Modelo de datos y enums
├── Repositories/
│   └── TaskRepository.cs    # Lógica de acceso a datos en memoria
├── Program.cs               # Menú principal y punto de entrada
└── README.md
```

## Modelo de datos

### Task
| Propiedad    | Tipo         | Descripción                        |
|--------------|--------------|------------------------------------|
| Id           | int          | Identificador único                |
| Title        | string       | Título de la tarea                 |
| Description  | string       | Descripción detallada              |
| Status       | TaskStatus   | Pending / InProgress / Done        |
| CreatedAt    | DateTime     | Fecha y hora de creación           |
| Priority     | Priority     | Low / Medium / High                |

## Menú de opciones

```
--- MENU PRINCIPAL ---
1. Agregar tarea
2. Listar todas las tareas
3. Buscar tarea por ID
4. Actualizar tarea
5. Eliminar tarea
6. Salir
```

## Cómo ejecutar

```bash
dotnet run
```

## Notas de calidad de código

Este proyecto incluye code smells intencionales para análisis estático con herramientas como Codacy:

- **Método largo:** `AddTask()` supera las 30 líneas con lógica mezclada
- **Variables no descriptivas:** uso de `a`, `b`, `temp` en lugar de nombres semánticos
- **Código duplicado:** la validación de título duplicado se repite en `AddTask()` y `UpdateTask()`
- **Sin manejo de excepciones:** `DeleteTask()`, `GetTaskByIdMenu()`, `DeleteTaskMenu()` y `UpdateTaskMenu()` no capturan errores de parseo ni referencias nulas

## Requisitos

- .NET 6 o superior
