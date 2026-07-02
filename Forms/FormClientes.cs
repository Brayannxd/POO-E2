using System;
using System.Linq;
using System.Windows.Forms;
using Facturacion.Data;
using Facturacion.Models;

namespace Facturacion.Forms
{
    public partial class FormClientes : Form
    {
        private FacturacionContext db = new FacturacionContext();
        private int idSeleccionado = 0;

        public FormClientes() { InitializeComponent(); Cargar(); }

        private void Cargar()
        {
            dgv.DataSource = null;
            dgv.DataSource = db.Clientes.ToList();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                db.Clientes.Add(new Cliente
                {
                    Nombre = txtNombre.Text,
                    Cedula = txtCedula.Text,
                    Correo = txtCorreo.Text
                });
            }
            else
            {
                var c = db.Clientes.Find(idSeleccionado);
                if (c != null)
                {
                    c.Nombre = txtNombre.Text;
                    c.Cedula = txtCedula.Text;
                    c.Correo = txtCorreo.Text;
                }
            }
            db.SaveChanges();
            Limpiar();
            Cargar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;
            var c = db.Clientes.Find(idSeleccionado);
            if (c != null) db.Clientes.Remove(c);
            db.SaveChanges();
            Limpiar();
            Cargar();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = dgv.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["ClienteId"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtCedula.Text = fila.Cells["Cedula"].Value?.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value?.ToString();
        }

        private void Limpiar()
        {
            txtNombre.Clear(); txtCedula.Clear(); txtCorreo.Clear();
            idSeleccionado = 0;
        }
    }
}
