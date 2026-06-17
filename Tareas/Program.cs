using System.Text.Json;
using TareaEstruct;

Console.WriteLine("Consumo de API");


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

            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true,            // salida prolija
                PropertyNameCaseInsensitive = true
            };
            
            List<Tarea> ListaTareas = JsonSerializer.Deserialize<List<Tarea>>(body, opciones);

            Console.WriteLine("======================= Tareas No Completadas ==========================\n");
            foreach(Tarea tarea in ListaTareas)
            {
                if(tarea.Completed)
                {
                    EstadoTarea = "Completada";
                } else
                {
                    EstadoTarea = "Pendiente";
                }
                if(!tarea.Completed)
                {
                    Console.WriteLine($"Titulo: {tarea.Title}");
                    Console.WriteLine($"Estado: {EstadoTarea}\n");
                }
            }
            Console.WriteLine("========================================================================\n");
            Console.WriteLine("========================== Tareas Completadas ==========================\n");
            foreach(Tarea tarea in ListaTareas)
            {
                if(tarea.Completed)
                {
                    EstadoTarea = "Completada";
                } else
                {
                    EstadoTarea = "Pendiente";
                }
                if(tarea.Completed)
                {
                    Console.WriteLine($"Titulo: {tarea.Title}");
                    Console.WriteLine($"Estado: {EstadoTarea}\n");
                }
            }
            Console.WriteLine("========================================================================\n");

            string jsonFinal = JsonSerializer.Serialize(ListaTareas, opciones);
            await File.WriteAllTextAsync("tareas.json", jsonFinal);
            Console.WriteLine("\n[Archivo Creado] 'tareas.json' se ha guardado en el disco local.");

        }
        catch (Exception)
        {
            Console.WriteLine("sin conexión o servicio no disponible");
        }

        Console.WriteLine("\n=== Fin ===");
    }
}

await GetJSON();