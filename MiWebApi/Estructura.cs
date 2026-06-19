using System.Text.Json.Serialization;

namespace EstructuraDeChistes
{
    public class Chistes
    {
        private List<Bromas> bromass;

        [JsonPropertyName("jokes")]
        public List<Bromas> Bromass {get => bromass; set => bromass = value; }
    }
    public class Bromas
    {
        private string tipo;
        private string chiste;
        private string pregunta;
        private string remate;
        

        [JsonPropertyName("type")] 
        public string Tipo {get => tipo; set => tipo = value;}

        [JsonPropertyName("joke")] 
        public string Chiste {get => chiste; set => chiste = value;}

        [JsonPropertyName("setup")] 
        public string Pregunta {get => pregunta; set => pregunta = value;}

        [JsonPropertyName("delivery")] 
        public string Remate {get => remate; set => remate = value;}
    }
}