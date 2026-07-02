namespace Facturacion.Forms
{
    partial class FormClientes
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            txtNombre = new System.Windows.Forms.TextBox();
            txtCedula = new System.Windows.Forms.TextBox();
            txtCorreo = new System.Windows.Forms.TextBox();
            btnGuardar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            dgv = new System.Windows.Forms.DataGridView();
            SuspendLayout();

            string[] labels = { "Nombre:", "Cédula:", "Correo:" };
            System.Windows.Forms.TextBox[] txts = { txtNombre, txtCedula, txtCorreo };
            for (int i = 0; i < labels.Length; i++)
            {
                var lbl = new System.Windows.Forms.Label { Text = labels[i], Location = new System.Drawing.Point(10, 15 + i * 30), Size = new System.Drawing.Size(65, 20) };
                txts[i].Location = new System.Drawing.Point(80, 12 + i * 30);
                txts[i].Size = new System.Drawing.Size(220, 23);
                Controls.Add(lbl); Controls.Add(txts[i]);
            }

            btnGuardar.Text = "Guardar"; btnGuardar.Location = new System.Drawing.Point(80, 105); btnGuardar.Size = new System.Drawing.Size(100, 30);
            btnGuardar.Click += new System.EventHandler(btnGuardar_Click);

            btnEliminar.Text = "Eliminar"; btnEliminar.Location = new System.Drawing.Point(190, 105); btnEliminar.Size = new System.Drawing.Size(100, 30);
            btnEliminar.BackColor = System.Drawing.Color.LightCoral;
            btnEliminar.Click += new System.EventHandler(btnEliminar_Click);

            dgv.Location = new System.Drawing.Point(10, 150); dgv.Size = new System.Drawing.Size(460, 200);
            dgv.ReadOnly = true; dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_CellClick);

            Controls.AddRange(new System.Windows.Forms.Control[] { btnGuardar, btnEliminar, dgv });
            ClientSize = new System.Drawing.Size(480, 370); Text = "Clientes"; ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtNombre, txtCedula, txtCorreo;
        private System.Windows.Forms.Button btnGuardar, btnEliminar;
        private System.Windows.Forms.DataGridView dgv;
    }
}
