using System.Collections.Generic;

namespace Facturacion.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Correo { get; set; }
        public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    }
}
