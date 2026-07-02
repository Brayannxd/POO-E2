using System;
using System.Linq;
using System.Windows.Forms;
using Facturacion.Data;
using Facturacion.Models;

namespace Facturacion.Forms
{
    public partial class FormProductos : Form
    {
        private FacturacionContext db = new FacturacionContext();
        private int idSeleccionado = 0;

        public FormProductos() { InitializeComponent(); Cargar(); }

        private void Cargar()
        {
            dgv.DataSource = null;
            dgv.DataSource = db.Productos.ToList();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                db.Productos.Add(new Producto
                {
                    Nombre = txtNombre.Text,
                    Precio = decimal.Parse(txtPrecio.Text)
                });
            }
            else
            {
                var p = db.Productos.Find(idSeleccionado);
                if (p != null) { p.Nombre = txtNombre.Text; p.Precio = decimal.Parse(txtPrecio.Text); }
            }
            db.SaveChanges();
            Limpiar();
            Cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            var p = db.Productos.Find(idSeleccionado);
            if (p != null) db.Productos.Remove(p);
            db.SaveChanges();
            Limpiar();
            Cargar();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = dgv.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["ProductoId"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtPrecio.Text = fila.Cells["Precio"].Value?.ToString();
        }

        private void Limpiar()
        {
            txtNombre.Clear(); txtPrecio.Clear();
            idSeleccionado = 0;
        }
    }
}
