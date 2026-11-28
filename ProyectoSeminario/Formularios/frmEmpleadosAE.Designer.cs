namespace ProyectoSeminario.Windows.Formularios
{
    partial class frmEmpleadosAE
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
            panelFormulario = new Panel();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDocumento = new TextBox();
            txtPorcentajeComision = new TextBox();
            cboSexo = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblAyuda = new Label();
            panelBotones = new Panel();
            btnAceptar = new Button();
            btnCancelar = new Button();
            errorProvider1 = new ErrorProvider(components);
            panelEncabezado.SuspendLayout();
            panelFormulario.SuspendLayout();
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
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(620, 112);
            panelEncabezado.TabIndex = 0;
            // 
            // lblTituloAE
            // 
            lblTituloAE.AutoSize = true;
            lblTituloAE.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTituloAE.ForeColor = Color.White;
            lblTituloAE.Location = new Point(35, 22);
            lblTituloAE.Name = "lblTituloAE";
            lblTituloAE.Text = "Agregar empleado";
            // 
            // lblSubtituloAE
            // 
            lblSubtituloAE.AutoSize = true;
            lblSubtituloAE.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtituloAE.ForeColor = Color.FromArgb(240, 151, 81);
            lblSubtituloAE.Location = new Point(38, 76);
            lblSubtituloAE.Name = "lblSubtituloAE";
            lblSubtituloAE.Text = "COMPLETÁ LOS DATOS DEL NUEVO EMPLEADO";
            // 
            // panelFormulario
            // 
            panelFormulario.BackColor = Color.FromArgb(246, 243, 238);
            panelFormulario.Controls.Add(label1);
            panelFormulario.Controls.Add(txtNombre);
            panelFormulario.Controls.Add(label2);
            panelFormulario.Controls.Add(txtApellido);
            panelFormulario.Controls.Add(label3);
            panelFormulario.Controls.Add(txtDocumento);
            panelFormulario.Controls.Add(label4);
            panelFormulario.Controls.Add(txtPorcentajeComision);
            panelFormulario.Controls.Add(label5);
            panelFormulario.Controls.Add(cboSexo);
            panelFormulario.Controls.Add(lblAyuda);
            panelFormulario.Dock = DockStyle.Fill;
            panelFormulario.Name = "panelFormulario";
            panelFormulario.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(51, 48, 47);
            label1.Location = new Point(38, 22);
            label1.Name = "label1";
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.Font = new Font("Segoe UI", 11F);
            txtNombre.Location = new Point(38, 45);
            txtNombre.MaxLength = 25;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(538, 27);
            txtNombre.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(51, 48, 47);
            label2.Location = new Point(38, 89);
            label2.Name = "label2";
            label2.Text = "Apellido";
            // 
            // txtApellido
            // 
            txtApellido.BackColor = Color.White;
            txtApellido.Font = new Font("Segoe UI", 11F);
            txtApellido.Location = new Point(38, 112);
            txtApellido.MaxLength = 20;
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(538, 27);
            txtApellido.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(51, 48, 47);
            label3.Location = new Point(38, 157);
            label3.Name = "label3";
            label3.Text = "Documento";
            // 
            // txtDocumento
            // 
            txtDocumento.BackColor = Color.White;
            txtDocumento.Font = new Font("Segoe UI", 11F);
            txtDocumento.Location = new Point(38, 180);
            txtDocumento.MaxLength = 8;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(255, 27);
            txtDocumento.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(51, 48, 47);
            label4.Location = new Point(320, 157);
            label4.Name = "label4";
            label4.Text = "Comisión (%)";
            // 
            // txtPorcentajeComision
            // 
            txtPorcentajeComision.BackColor = Color.White;
            txtPorcentajeComision.Font = new Font("Segoe UI", 11F);
            txtPorcentajeComision.Location = new Point(320, 180);
            txtPorcentajeComision.MaxLength = 3;
            txtPorcentajeComision.Name = "txtPorcentajeComision";
            txtPorcentajeComision.Size = new Size(256, 27);
            txtPorcentajeComision.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(51, 48, 47);
            label5.Location = new Point(38, 226);
            label5.Name = "label5";
            label5.Text = "Sexo";
            // 
            // cboSexo
            // 
            cboSexo.BackColor = Color.White;
            cboSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSexo.Font = new Font("Segoe UI", 11F);
            cboSexo.FormattingEnabled = true;
            cboSexo.Items.AddRange(new object[] { "Hombre", "Mujer" });
            cboSexo.Location = new Point(38, 249);
            cboSexo.Name = "cboSexo";
            cboSexo.Size = new Size(538, 28);
            cboSexo.TabIndex = 4;
            // 
            // lblAyuda
            // 
            lblAyuda.AutoSize = true;
            lblAyuda.Font = new Font("Segoe UI", 9F);
            lblAyuda.ForeColor = Color.FromArgb(107, 100, 96);
            lblAyuda.Location = new Point(38, 291);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Text = "Completá todos los campos para guardar los datos del empleado.";
            // 
            // panelBotones
            // 
            panelBotones.BackColor = Color.FromArgb(235, 230, 225);
            panelBotones.Controls.Add(btnAceptar);
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Dock = DockStyle.Bottom;
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(620, 86);
            panelBotones.TabIndex = 2;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(139, 43, 39);
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(414, 21);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(162, 44);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(215, 209, 204);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(51, 48, 47);
            btnCancelar.Location = new Point(236, 21);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(162, 44);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmEmpleadosAE
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 238);
            CancelButton = btnCancelar;
            ClientSize = new Size(620, 540);
            Controls.Add(panelFormulario);
            Controls.Add(panelBotones);
            Controls.Add(panelEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmEmpleadosAE";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar empleado";
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblTituloAE;
        private Label lblSubtituloAE;
        private Panel panelFormulario;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDocumento;
        private TextBox txtPorcentajeComision;
        private ComboBox cboSexo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblAyuda;
        private Panel panelBotones;
        private Button btnAceptar;
        private Button btnCancelar;
        private ErrorProvider errorProvider1;
    }
}
