namespace Facturacion.Forms
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            btnClientes = new System.Windows.Forms.Button();
            btnProductos = new System.Windows.Forms.Button();
            btnFacturas = new System.Windows.Forms.Button();
            btnSalir = new System.Windows.Forms.Button();
            var lblTitulo = new System.Windows.Forms.Label();
            SuspendLayout();

            lblTitulo.Text = "Sistema de Facturación";
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitulo.Location = new System.Drawing.Point(50, 20);
            lblTitulo.Size = new System.Drawing.Size(260, 30);

            string[] textos = { "Clientes", "Productos", "Facturas", "Salir" };
            System.Windows.Forms.Button[] btns = { btnClientes, btnProductos, btnFacturas, btnSalir };
            System.EventHandler[] eventos = { btnClientes_Click, btnProductos_Click, btnFacturas_Click, btnSalir_Click };

            for (int i = 0; i < btns.Length; i++)
            {
                btns[i].Text = textos[i];
                btns[i].Size = new System.Drawing.Size(220, 40);
                btns[i].Location = new System.Drawing.Point(60, 65 + i * 50);
                btns[i].Click += eventos[i];
            }
            btnSalir.BackColor = System.Drawing.Color.LightCoral;

            ClientSize = new System.Drawing.Size(350, 290);
            Controls.Add(lblTitulo);
            Controls.AddRange(btns);
            Text = "Sistema de Facturación";
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnClientes, btnProductos, btnFacturas, btnSalir;
    }
}
