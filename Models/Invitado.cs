using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace EventMaster.Models
{
    [Table("Invitados")]
    public class Invitado : AuditableEntity
    {
        [Indexed]
        public int EventoId { get; set; }

        [MaxLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public bool Asistio { get; set; } = false;

        public string NotasAdicionales { get; set; } = string.Empty; 
    }
}
