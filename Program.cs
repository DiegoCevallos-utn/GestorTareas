using System;
using System.Collections.Generic;
using System.Linq;

record Tarea(string Nombre, int Prioridad, bool Completada);

class Program
{
    static void Main()
    {
        var tareas = new List<Tarea>();
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n=== GESTOR DE TAREAS ===");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Listar tareas");
            Console.WriteLine("3. Marcar como hecha");
            Console.WriteLine("4. Eliminar tarea");
            Console.WriteLine("5. Salir");
            Console.Write("Elige una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarTarea(tareas);
                    break;
                case "2":
                    ListarTareas(tareas);
                    break;
                case "3":
                    MarcarComoHecha(tareas);
                    break;
                case "4":
                    EliminarTarea(tareas);
                    break;
                case "5":
                    salir = true;
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }
        }
    }

    static void AgregarTarea(List<Tarea> tareas)
    {
        Console.Write("Nombre de la tarea: ");
        string nombre = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre de la tarea no puede estar vacío.");
            return;
        }

        Console.Write("Prioridad (1 = Alta, 2 = Media, 3 = Baja): ");
        if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
        {
            Console.WriteLine("Prioridad no válida. Ingresa un número del 1 al 3.");
            return;
        }

        tareas.Add(new Tarea(nombre, prioridad, false));
        Console.WriteLine($"Tarea '{nombre}' agregada con prioridad {prioridad}.");
    }

    static void ListarTareas(List<Tarea> tareas)
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas registradas.");
            return;
        }

        Console.WriteLine("\n--- Lista de Tareas ---");
        for (int i = 0; i < tareas.Count; i++)
        {
            var t = tareas[i];
            string estado = t.Completada ? "[X]" : "[ ]";
            Console.WriteLine($"{i + 1}. {estado} {t.Nombre} (Prioridad: {t.Prioridad})");
        }
        Console.WriteLine($"Total: {tareas.Count} tarea(s)");
    }

    static void MarcarComoHecha(List<Tarea> tareas)
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas registradas.");
            return;
        }

        ListarTareas(tareas);
        Console.Write("Número de tarea a marcar como hecha: ");
        string? entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out int numero))
        {
            Console.WriteLine("Entrada inválida. Debes ingresar un número de tarea.");
            Console.WriteLine("----------------------------------------");
            return;
        }

        if (numero < 1 || numero > tareas.Count)
        {
            Console.WriteLine("El número de tarea está fuera del rango disponible.");
            Console.WriteLine("----------------------------------------");
            return;
        }

        int indice = numero - 1;
        Tarea tareaActual = tareas[indice];

        if (tareaActual.Completada)
        {
            Console.WriteLine($"La tarea '{tareaActual.Nombre}' ya estaba marcada como hecha.");
            Console.WriteLine("----------------------------------------");
            return;
        }

        tareas[indice] = tareaActual with { Completada = true };
        Console.WriteLine($"Tarea '{tareas[indice].Nombre}' marcada como hecha.");
        Console.WriteLine("----------------------------------------");
    }

    static void EliminarTarea(List<Tarea> tareas)
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas registradas para eliminar.");
            return;
        }

        ListarTareas(tareas);
        Console.Write("Número de tarea a eliminar: ");
        string? entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out int numero))
        {
            Console.WriteLine("Entrada inválida. Debes ingresar un número de tarea.");
            return;
        }

        if (numero < 1 || numero > tareas.Count)
        {
            Console.WriteLine("El número de tarea está fuera del rango disponible.");
            return;
        }

        int indice = numero - 1;
        string nombreEliminado = tareas[indice].Nombre;
        tareas.RemoveAt(indice);
        Console.WriteLine($"Tarea '{nombreEliminado}' eliminada. Tareas restantes: {tareas.Count}");
        Console.WriteLine("----------------------------------------");
    }
}