namespace Facturacion.Forms
{
    partial class FormFacturas
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            cbCliente = new System.Windows.Forms.ComboBox();
            cbProducto = new System.Windows.Forms.ComboBox();
            txtCantidad = new System.Windows.Forms.TextBox();
            btnNuevaFactura = new System.Windows.Forms.Button();
            btnAgregarDetalle = new System.Windows.Forms.Button();
            btnEliminarFactura = new System.Windows.Forms.Button();
            btnReporte = new System.Windows.Forms.Button();
            lblFacturaActual = new System.Windows.Forms.Label();
            dgvFacturas = new System.Windows.Forms.DataGridView();
            dgvDetalles = new System.Windows.Forms.DataGridView();
            dgvReporte = new System.Windows.Forms.DataGridView();
            cbClienteReporte = new System.Windows.Forms.ComboBox();
            SuspendLayout();

            // Fila 1 - Cliente y nueva factura
            var lblCliente = new System.Windows.Forms.Label { Text = "Cliente:", Location = new System.Drawing.Point(10, 15), Size = new System.Drawing.Size(60, 20) };
            cbCliente.Location = new System.Drawing.Point(75, 12); cbCliente.Size = new System.Drawing.Size(200, 23);
            btnNuevaFactura.Text = "Nueva Factura"; btnNuevaFactura.Location = new System.Drawing.Point(285, 10); btnNuevaFactura.Size = new System.Drawing.Size(120, 28);
            btnNuevaFactura.Click += new System.EventHandler(btnNuevaFactura_Click);

            // Fila 2 - Producto y cantidad
            var lblProducto = new System.Windows.Forms.Label { Text = "Producto:", Location = new System.Drawing.Point(10, 50), Size = new System.Drawing.Size(65, 20) };
            cbProducto.Location = new System.Drawing.Point(75, 47); cbProducto.Size = new System.Drawing.Size(200, 23);
            var lblCantidad = new System.Windows.Forms.Label { Text = "Cantidad:", Location = new System.Drawing.Point(285, 50), Size = new System.Drawing.Size(65, 20) };
            txtCantidad.Location = new System.Drawing.Point(355, 47); txtCantidad.Size = new System.Drawing.Size(60, 23); txtCantidad.Text = "1";
            btnAgregarDetalle.Text = "Agregar"; btnAgregarDetalle.Location = new System.Drawing.Point(425, 45); btnAgregarDetalle.Size = new System.Drawing.Size(80, 28);
            btnAgregarDetalle.Click += new System.EventHandler(btnAgregarDetalle_Click);

            // Factura actual y eliminar
            lblFacturaActual.Text = "Ninguna factura seleccionada"; lblFacturaActual.Location = new System.Drawing.Point(10, 85); lblFacturaActual.Size = new System.Drawing.Size(250, 20);
            btnEliminarFactura.Text = "Eliminar Factura"; btnEliminarFactura.Location = new System.Drawing.Point(425, 80); btnEliminarFactura.Size = new System.Drawing.Size(120, 28);
            btnEliminarFactura.BackColor = System.Drawing.Color.LightCoral;
            btnEliminarFactura.Click += new System.EventHandler(btnEliminarFactura_Click);

            // Grid facturas
            var lblFacturas = new System.Windows.Forms.Label { Text = "Facturas:", Location = new System.Drawing.Point(10, 115), Size = new System.Drawing.Size(70, 20) };
            dgvFacturas.Location = new System.Drawing.Point(10, 135); dgvFacturas.Size = new System.Drawing.Size(555, 150);
            dgvFacturas.ReadOnly = true; dgvFacturas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvFacturas_CellClick);

            // Grid detalles
            var lblDetalles = new System.Windows.Forms.Label { Text = "Detalles:", Location = new System.Drawing.Point(10, 295), Size = new System.Drawing.Size(70, 20) };
            dgvDetalles.Location = new System.Drawing.Point(10, 315); dgvDetalles.Size = new System.Drawing.Size(555, 130);
            dgvDetalles.ReadOnly = true;

            // Reporte por cliente
            var lblReporte = new System.Windows.Forms.Label { Text = "Reporte por cliente:", Location = new System.Drawing.Point(10, 460), Size = new System.Drawing.Size(140, 20) };
            cbClienteReporte = new System.Windows.Forms.ComboBox();
            cbClienteReporte.Location = new System.Drawing.Point(155, 457); cbClienteReporte.Size = new System.Drawing.Size(200, 23);
            btnReporte.Text = "Ver Reporte"; btnReporte.Location = new System.Drawing.Point(365, 455); btnReporte.Size = new System.Drawing.Size(100, 28);
            btnReporte.Click += new System.EventHandler(btnReporte_Click);
            dgvReporte.Location = new System.Drawing.Point(10, 495); dgvReporte.Size = new System.Drawing.Size(555, 130);
            dgvReporte.ReadOnly = true;

            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblCliente, cbCliente, btnNuevaFactura,
                lblProducto, cbProducto, lblCantidad, txtCantidad, btnAgregarDetalle,
                lblFacturaActual, btnEliminarFactura,
                lblFacturas, dgvFacturas, lblDetalles, dgvDetalles,
                lblReporte, cbClienteReporte, btnReporte, dgvReporte
            });

            ClientSize = new System.Drawing.Size(580, 640); Text = "Facturas";
            ResumeLayout(false);
        }

        private System.Windows.Forms.ComboBox cbCliente, cbProducto, cbClienteReporte;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Button btnNuevaFactura, btnAgregarDetalle, btnEliminarFactura, btnReporte;
        private System.Windows.Forms.Label lblFacturaActual;
        private System.Windows.Forms.DataGridView dgvFacturas, dgvDetalles, dgvReporte;
    }
}
