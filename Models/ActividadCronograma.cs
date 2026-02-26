using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventMaster.Models
{
    [Table("Cronograma")]
    public class ActividadCronograma : AuditableEntity
    {
        [Indexed]
        public int EventoId { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        [MaxLength(150)]
        public string TituloActividad { get; set; } = string.Empty;

        public string NotasLogistica { get; set; } = string.Empty;

        public bool Completada { get; set; }
    }
}
