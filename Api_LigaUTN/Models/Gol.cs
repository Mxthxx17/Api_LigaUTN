using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api_LigaUTN.Models
{
    public class Gol
    {
        public int Id { get; set; }

        [Range(1, 120)]
        public int Minuto { get; set; }

        public int PartidoId { get; set; }
        [JsonIgnore]
        public Partido? Partido { get; set; }

        public int JugadorId { get; set; }
        public Jugador? Jugador { get; set; }
    }
}
