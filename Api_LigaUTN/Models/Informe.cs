using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api_LigaUTN.Models
{
    public class Informe
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Observaciones { get; set; } = "";

        public DateTime FechaRegistro { get; set; }

        public int PartidoId { get; set; }
        [JsonIgnore]
        public Partido? Partido { get; set; }
    }
}
