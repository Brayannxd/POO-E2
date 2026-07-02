using System.Windows.Forms;

namespace Facturacion.Forms
{
    public partial class FormMenu : Form
    {
        public FormMenu() { InitializeComponent(); }
        private void btnClientes_Click(object sender, System.EventArgs e) { new FormClientes().ShowDialog(); }
        private void btnProductos_Click(object sender, System.EventArgs e) { new FormProductos().ShowDialog(); }
        private void btnFacturas_Click(object sender, System.EventArgs e) { new FormFacturas().ShowDialog(); }
        private void btnSalir_Click(object sender, System.EventArgs e) { Application.Exit(); }
    }
}
