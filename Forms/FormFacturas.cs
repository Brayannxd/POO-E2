using System;
using System.Linq;
using System.Windows.Forms;
using Facturacion.Data;
using Facturacion.Models;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Forms
{
    public partial class FormFacturas : Form
    {
        private FacturacionContext db = new FacturacionContext();
        private int facturaSeleccionada = 0;

        public FormFacturas() { InitializeComponent(); CargarClientes(); CargarProductos(); CargarFacturas(); }

        private void CargarClientes()
        {
            cbCliente.DataSource = db.Clientes.ToList();
            cbCliente.DisplayMember = "Nombre";
            cbCliente.ValueMember = "ClienteId";
        }

        private void CargarProductos()
        {
            cbProducto.DataSource = db.Productos.ToList();
            cbProducto.DisplayMember = "Nombre";
            cbProducto.ValueMember = "ProductoId";
        }

        private void CargarFacturas()
        {
            dgvFacturas.DataSource = db.Facturas
                .Include(f => f.Cliente)
                .Select(f => new { f.FacturaId, Cliente = f.Cliente.Nombre, f.Fecha, f.Total })
                .ToList();
        }

        private void CargarDetalles(int facturaId)
        {
            dgvDetalles.DataSource = db.DetallesFactura
                .Include(d => d.Producto)
                .Where(d => d.FacturaId == facturaId)
                .Select(d => new { d.DetalleId, Producto = d.Producto.Nombre, d.Cantidad, d.Subtotal })
                .ToList();
        }

        private void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            var factura = new Factura
            {
                ClienteId = Convert.ToInt32(cbCliente.SelectedValue),
                Fecha = DateTime.Now,
                Total = 0
            };
            db.Facturas.Add(factura);
            db.SaveChanges();
            facturaSeleccionada = factura.FacturaId;
            lblFacturaActual.Text = "Factura #" + facturaSeleccionada;
            CargarFacturas();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (facturaSeleccionada == 0) { MessageBox.Show("Crea una factura primero."); return; }

            int productoId = Convert.ToInt32(cbProducto.SelectedValue);
            int cantidad = int.Parse(txtCantidad.Text);
            var producto = db.Productos.Find(productoId);
            decimal subtotal = producto.Precio * cantidad;

            db.DetallesFactura.Add(new DetalleFactura
            {
                FacturaId = facturaSeleccionada,
                ProductoId = productoId,
                Cantidad = cantidad,
                Subtotal = subtotal
            });

            var factura = db.Facturas.Find(facturaSeleccionada);
            factura.Total += subtotal;

            db.SaveChanges();
            CargarDetalles(facturaSeleccionada);
            CargarFacturas();
        }

        private void btnEliminarFactura_Click(object sender, EventArgs e)
        {
            if (facturaSeleccionada == 0) return;
            var detalles = db.DetallesFactura.Where(d => d.FacturaId == facturaSeleccionada).ToList();
            db.DetallesFactura.RemoveRange(detalles);
            var factura = db.Facturas.Find(facturaSeleccionada);
            if (factura != null) db.Facturas.Remove(factura);
            db.SaveChanges();
            facturaSeleccionada = 0;
            lblFacturaActual.Text = "Ninguna factura seleccionada";
            dgvDetalles.DataSource = null;
            CargarFacturas();
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            var clienteId = Convert.ToInt32(cbClienteReporte.SelectedValue);
            dgvReporte.DataSource = db.Facturas
                .Include(f => f.Cliente)
                .Where(f => f.ClienteId == clienteId)
                .Select(f => new { f.FacturaId, Cliente = f.Cliente.Nombre, f.Fecha, f.Total })
                .ToList();
        }

        private void dgvFacturas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            facturaSeleccionada = Convert.ToInt32(dgvFacturas.Rows[e.RowIndex].Cells["FacturaId"].Value);
            lblFacturaActual.Text = "Factura #" + facturaSeleccionada;
            CargarDetalles(facturaSeleccionada);
        }
    }
}
