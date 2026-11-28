namespace ProyectoSeminario.Windows.Formularios
{
    partial class frmCategoriasAE
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelEncabezado = new Panel();
            lblTituloAE = new Label();
            lblSubtituloAE = new Label();
            label1 = new Label();
            txtNombreCategoria = new TextBox();
            lblAyuda = new Label();
            panelBotones = new Panel();
            btnCancelar = new Button();
            btnAceptar = new Button();
            errorProvider1 = new ErrorProvider(components);
            panelEncabezado.SuspendLayout();
            panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // panelEncabezado
            //
            panelEncabezado.BackColor = Color.FromArgb(36, 37, 42);
            panelEncabezado.Controls.Add(lblTituloAE);
            panelEncabezado.Controls.Add(lblSubtituloAE);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(590, 126);
            panelEncabezado.TabIndex = 0;
            //
            // lblTituloAE
            //
            lblTituloAE.AutoSize = true;
            lblTituloAE.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTituloAE.ForeColor = Color.White;
            lblTituloAE.Location = new Point(32, 26);
            lblTituloAE.Name = "lblTituloAE";
            lblTituloAE.Text = "Agregar categoría";
            //
            // lblSubtituloAE
            //
            lblSubtituloAE.AutoSize = true;
            lblSubtituloAE.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtituloAE.ForeColor = Color.FromArgb(240, 151, 81);
            lblSubtituloAE.Location = new Point(35, 80);
            lblSubtituloAE.Name = "lblSubtituloAE";
            lblSubtituloAE.Text = "REGISTRÁ UNA NUEVA CATEGORÍA";
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(49, 45, 45);
            label1.Location = new Point(36, 167);
            label1.Name = "label1";
            label1.Text = "Nombre de la categoría";
            //
            // txtNombreCategoria
            //
            txtNombreCategoria.BackColor = Color.White;
            txtNombreCategoria.BorderStyle = BorderStyle.FixedSingle;
            txtNombreCategoria.Font = new Font("Segoe UI", 12F);
            txtNombreCategoria.Location = new Point(40, 203);
            txtNombreCategoria.MaxLength = 20;
            txtNombreCategoria.Name = "txtNombreCategoria";
            txtNombreCategoria.Size = new Size(497, 29);
            txtNombreCategoria.TabIndex = 1;
            //
            // lblAyuda
            //
            lblAyuda.AutoSize = true;
            lblAyuda.Font = new Font("Segoe UI", 9F);
            lblAyuda.ForeColor = Color.FromArgb(115, 108, 103);
            lblAyuda.Location = new Point(40, 246);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Text = "Ingresá un nombre de hasta 20 caracteres.";
            //
            // panelBotones
            //
            panelBotones.BackColor = Color.FromArgb(235, 230, 225);
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnAceptar);
            panelBotones.Dock = DockStyle.Bottom;
            panelBotones.Location = new Point(0, 312);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(590, 83);
            panelBotones.TabIndex = 3;
            //
            // btnCancelar
            //
            btnCancelar.BackColor = Color.FromArgb(218, 213, 208);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(51, 47, 45);
            btnCancelar.Location = new Point(274, 20);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(125, 43);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            //
            // btnAceptar
            //
            btnAceptar.BackColor = Color.FromArgb(139, 43, 39);
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(412, 20);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(125, 43);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // frmCategoriasAE
            //
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 238);
            CancelButton = btnCancelar;
            ClientSize = new Size(590, 395);
            Controls.Add(panelBotones);
            Controls.Add(lblAyuda);
            Controls.Add(txtNombreCategoria);
            Controls.Add(label1);
            Controls.Add(panelEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmCategoriasAE";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar categoría";
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblTituloAE;
        private Label lblSubtituloAE;
        private TextBox txtNombreCategoria;
        private Button btnCancelar;
        private Button btnAceptar;
        private Label label1;
        private Label lblAyuda;
        private Panel panelBotones;
        private ErrorProvider errorProvider1;
    }
}
