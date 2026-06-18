using System.Text.Json.Serialization;

namespace DatosDeUsuario
{
    class Usuario
    {
        private string nombreUsu;
        private string correoUsu;
        private Domicilio domicilioUsu;

        [JsonPropertyName("name")] 
        public string NombreUsu{get=>nombreUsu; set=>nombreUsu=value;}
        
        [JsonPropertyName("email")] 
        public string CorreoUsu{get=>correoUsu; set=>correoUsu=value;}

        [JsonPropertyName("address")] 
        public Domicilio DomicilioUsu{get=>domicilioUsu; set=>domicilioUsu=value;}

        public class Domicilio
        {
            private string suite;
            private string calle;
            private string ciudad;

            [JsonPropertyName("suite")] 
            public string Suite{get=>suite; set=>suite=value;}

            [JsonPropertyName("street")] 
            public string Calle{get=>calle; set=>calle=value;}

            [JsonPropertyName("city")] 
            public string Ciudad{get=>ciudad; set=>ciudad=value;}
        }
    }
}