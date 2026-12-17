using System.ComponentModel.DataAnnotations;

namespace Api_LigaUTN.Models
{
    public class Partido
    {
        public int Id { get; set; }

        public DateOnly Fecha { get; set; }

        [Required]
        [MaxLength(100)]
        public string Cancha { get; set; } = "";

        public int EquipoLocalId { get; set; }
        public Equipo? EquipoLocal { get; set; }

        public int EquipoVisitanteId { get; set; }
        public Equipo? EquipoVisitante { get; set; }

        public int? ArbitroId { get; set; }
        public Arbitro? Arbitro { get; set; }

        public List<Convocatoria> Convocados { get; set; } = new List<Convocatoria>();
        public List<Gol> Goles { get; set; } = new List<Gol>();

        public Informe? Informe { get; set; }
    }
}
