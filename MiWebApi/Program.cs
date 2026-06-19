using System.Text.Json;
using EstructuraDeChistes;

Console.WriteLine("========================= 6 Chistes De Programacion =========================\n");

await GetJSON();

static async Task GetJSON()
{
    string url = "https://v2.jokeapi.dev/joke/Programming?lang=es&blacklistFlags=religious&amount=6";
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
            Chistes DatosChistes = JsonSerializer.Deserialize<Chistes>(body, opciones);
            
            for(int i = 0; i < DatosChistes.Bromass.Count; i++)
            {
                if(DatosChistes.Bromass[i].Tipo == "twopart")
                {
                    Console.WriteLine($"Chiste N°{i+1}: {DatosChistes.Bromass[i].Pregunta} {DatosChistes.Bromass[i]
                    .Remate}");
                } else
                {
                    Console.WriteLine($"Chiste N°{i+1}: {DatosChistes.Bromass[i].Chiste}");
                }
                Console.WriteLine("===================================================================================\n");
            }

            Console.WriteLine("===================================================================================\n");

            string jsonFinal = JsonSerializer.Serialize(DatosChistes, opciones);
            await File.WriteAllTextAsync("chistes.json", jsonFinal);
            Console.WriteLine("[Archivo Creado] 'chistes.json' se ha guardado correctamente.\n");
        }
        catch (Exception)
        {
            Console.WriteLine("sin conexión o servicio no disponible");
        }
    }
}

Console.WriteLine("==================================== Fin ====================================");