using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api_LigaUTN.Models
{
    public class Equipo
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Facultad { get; set; } = "";

        [JsonIgnore] // sin esto sale el error del ciclo
        public List<Jugador> Jugadores { get; set; } = new List<Jugador>();
    }
}
