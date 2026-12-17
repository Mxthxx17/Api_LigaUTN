using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api_LigaUTN.Models
{
    public class Jugador
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string Cedula { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Nombres { get; set; } = "";

        public DateOnly FechaNacimiento { get; set; }

        [MaxLength(50)]
        public string? Apodo { get; set; } // no tienen apodo

        public int NumeroCamiseta { get; set; }

        public int EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        [JsonIgnore]
        public List<Convocatoria> Convocatorias { get; set; } = new List<Convocatoria>();

        [JsonIgnore]
        public List<Gol> Goles { get; set; } = new List<Gol>();
    }
}
