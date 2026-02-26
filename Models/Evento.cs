using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventMaster.Models
{
    [Table("Eventos")]
    public class Evento : AuditableEntity
    {
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public DateTime FechaEvento { get; set; }

        public string Lugar { get; set; } = string.Empty;

        public decimal PresupuestoTotal { get; set; }

        public decimal CostoEstimadoPorPersona { get; set; }

        [Ignore]
        public bool EsDiaDelEvento => DateTime.Now.Date == FechaEvento.Date;
    }
}
