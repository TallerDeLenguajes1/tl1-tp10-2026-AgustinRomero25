using System.Text.Json;
using TareaEstruct;

Console.WriteLine("Hello, World!");


static async Task GetJSON()
{
    string url = "https://jsonplaceholder.typicode.com/todos/";
    using(HttpClient client = new HttpClient())
    {
        string EstadoTarea = "";
        try
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();                       // 2xx o lanza excepción
            string body = await response.Content.ReadAsStringAsync();
            List<Tarea> ListaTareas = JsonSerializer.Deserialize<List<Tarea>>(body);

            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true,            // salida prolija
                PropertyNameCaseInsensitive = true
            };
            
            foreach(Tarea tarea in ListaTareas)
            {
                if(tarea.Completed)
                {
                    EstadoTarea = "Completada";
                } else
                {
                    EstadoTarea = "Pendiente";
                }
                Console.WriteLine("======================= Tareas No Completadas ==========================");
                if(!tarea.Completed)
                {
                    Console.WriteLine($"Titulo: {tarea.Title}");
                    Console.WriteLine($"Estado: {EstadoTarea}");
                }
                Console.WriteLine("========================================================================");
                Console.WriteLine("========================== Tareas Completadas ==========================");
                if(tarea.Completed)
                {
                    Console.WriteLine($"Titulo: {tarea.Title}");
                    Console.WriteLine($"Estado: {EstadoTarea}");
                }
                Console.WriteLine("========================================================================");
            }
        }
        catch (Exception)
        {
            Console.WriteLine("sin conexión o servicio no disponible");
        }

        Console.WriteLine("\n=== Fin ===");
    }
}