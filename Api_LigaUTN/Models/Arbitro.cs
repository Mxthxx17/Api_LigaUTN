using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api_LigaUTN.Models
{
    public class Arbitro
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [MaxLength(50)]
        public string Categoria { get; set; } = "";

        [JsonIgnore]
        public List<Partido> Partidos { get; set; } = new List<Partido>();
    }
}
