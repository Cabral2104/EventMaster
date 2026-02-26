using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventMaster.Models
{
    [Table("Insumos")]
    public class Insumo : AuditableEntity
    {
        [Indexed]
        public int EventoId { get; set; }

        [MaxLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        public decimal Cantidad { get; set; }

        [MaxLength(20)]
        public string UnidadMedida { get; set; } = string.Empty; // Litros, Kilos, Piezas

        // Puede ser null si aún no hay un invitado asignado para llevarlo
        public int? AsignadoA_InvitadoId { get; set; }

        public bool Entregado { get; set; }
    }
}
