using DatosDeUsuario;
using System.Text.Json;
using System.Text.Json.Serialization;

Console.WriteLine("=============================== Datos Del Usuario v1 ==================================\n");
int UsuariosAProcesar = 5;
await GetJSON(UsuariosAProcesar);

static async Task GetJSON(int cantidad)
{
    string url = "https://jsonplaceholder.typicode.com/users";
    using(HttpClient client = new HttpClient())
    {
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
            List<Usuario> DatosUsu = JsonSerializer.Deserialize<List<Usuario>>(body, opciones);

            Console.WriteLine("======================= Datos De Los Primeros 5 Usuarios ==========================\n");
            
            for(int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"Usuario N°{i+1}: {DatosUsu[i].NombreUsu}\nEmail: {DatosUsu[i].CorreoUsu}\nDomicilio: {DatosUsu[i].DomicilioUsu.Suite}, {DatosUsu[i].DomicilioUsu.Calle}, {DatosUsu[i].DomicilioUsu.Ciudad}");
                Console.WriteLine("===================================================================================\n");
            }

            Console.WriteLine("===================================================================================\n");

            string jsonFinal = JsonSerializer.Serialize(DatosUsu, opciones);
            await File.WriteAllTextAsync("usuarios.json", jsonFinal);
            Console.WriteLine("[Archivo Creado] 'usuarios.json' se ha guardado correctamente.\n");
        }
        catch (Exception)
        {
            Console.WriteLine("sin conexión o servicio no disponible");
        }

        Console.WriteLine("\n===================================== Fin =======================================");
    }
}