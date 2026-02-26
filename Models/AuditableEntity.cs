using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventMaster.Models
{
    public abstract class AuditableEntity
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }

        [MaxLength(50)]
        public string CreadoPor { get; set; } = "AdminLocal";

        [MaxLength(50)]
        public string? ModificadoPor { get; set; }
    }
}
