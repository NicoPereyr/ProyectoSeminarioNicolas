namespace ProyectoSeminario.Windows.Formularios
{
    partial class frmProductosAE
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            panelEncabezado = new Panel();
            lblSubtituloAE = new Label();
            lblTituloAE = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            txtPrecio = new TextBox();
            cboCategorias = new ComboBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            panelEncabezado.SuspendLayout();
            SuspendLayout();
            // errorProvider1
            errorProvider1.ContainerControl = this;
            // panelEncabezado
            panelEncabezado.BackColor = Color.FromArgb(36, 37, 42);
            panelEncabezado.Controls.Add(lblSubtituloAE);
            panelEncabezado.Controls.Add(lblTituloAE);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(620, 104);
            panelEncabezado.TabIndex = 0;
            // lblSubtituloAE
            lblSubtituloAE.AutoSize = true;
            lblSubtituloAE.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtituloAE.ForeColor = Color.FromArgb(237, 146, 81);
            lblSubtituloAE.Location = new Point(30, 66);
            lblSubtituloAE.Name = "lblSubtituloAE";
            lblSubtituloAE.Text = "HAMBURGUESERÍA | PROYECTO SEMINARIO";
            // lblTituloAE
            lblTituloAE.AutoSize = true;
            lblTituloAE.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTituloAE.ForeColor = Color.White;
            lblTituloAE.Location = new Point(26, 19);
            lblTituloAE.Name = "lblTituloAE";
            lblTituloAE.Text = "Agregar producto";
            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(40, 40, 43);
            label1.Location = new Point(32, 133);
            label1.Name = "label1";
            label1.Text = "Nombre";
            // txtNombre
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(32, 159);
            txtNombre.MaxLength = 30;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(555, 27);
            txtNombre.TabIndex = 1;
            // label3
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(40, 40, 43);
            label3.Location = new Point(32, 210);
            label3.Name = "label3";
            label3.Text = "Precio";
            // txtPrecio
            txtPrecio.Font = new Font("Segoe UI", 11F);
            txtPrecio.Location = new Point(32, 236);
            txtPrecio.MaxLength = 10;
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(236, 27);
            txtPrecio.TabIndex = 2;
            // label4
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(40, 40, 43);
            label4.Location = new Point(302, 210);
            label4.Name = "label4";
            label4.Text = "Categoría";
            // cboCategorias
            cboCategorias.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategorias.Font = new Font("Segoe UI", 11F);
            cboCategorias.FormattingEnabled = true;
            cboCategorias.Location = new Point(302, 236);
            cboCategorias.Name = "cboCategorias";
            cboCategorias.Size = new Size(285, 28);
            cboCategorias.TabIndex = 3;
            // label2
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(40, 40, 43);
            label2.Location = new Point(32, 292);
            label2.Name = "label2";
            label2.Text = "Descripción";
            // txtDescripcion
            txtDescripcion.Font = new Font("Segoe UI", 10.5F);
            txtDescripcion.Location = new Point(32, 318);
            txtDescripcion.MaxLength = 250;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(555, 90);
            txtDescripcion.TabIndex = 4;
            // btnCancelar
            btnCancelar.BackColor = Color.FromArgb(224, 217, 212);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(41, 35, 34);
            btnCancelar.Location = new Point(299, 439);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(138, 43);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // btnAceptar
            btnAceptar.BackColor = Color.FromArgb(139, 43, 39);
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(449, 439);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(138, 43);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // frmProductosAE
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 238);
            CancelButton = btnCancelar;
            ClientSize = new Size(620, 510);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(txtDescripcion);
            Controls.Add(label2);
            Controls.Add(cboCategorias);
            Controls.Add(label4);
            Controls.Add(txtPrecio);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(panelEncabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmProductosAE";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar producto";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private ErrorProvider errorProvider1;
        private Panel panelEncabezado;
        private Label lblTituloAE;
        private Label lblSubtituloAE;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private TextBox txtPrecio;
        private ComboBox cboCategorias;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}
