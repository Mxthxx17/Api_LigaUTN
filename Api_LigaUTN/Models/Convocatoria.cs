using System.Text.Json.Serialization;

namespace Api_LigaUTN.Models
{
    public class Convocatoria
    {
        public int Id { get; set; }

        public int PartidoId { get; set; }
        [JsonIgnore]
        public Partido? Partido { get; set; }

        public int JugadorId { get; set; }
        public Jugador? Jugador { get; set; }

        public bool EsTitular { get; set; }
    }
}
