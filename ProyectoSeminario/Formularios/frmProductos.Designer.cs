namespace ProyectoSeminario.Windows.Formularios
{
    partial class frmProductos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelEncabezado = new Panel();
            lblTituloProductos = new Label();
            lblSubtituloProductos = new Label();
            topTS = new ToolStrip();
            tsbAgregar = new ToolStripButton();
            tsbEditar = new ToolStripButton();
            tsbBorrar = new ToolStripButton();
            tsbActivar = new ToolStripButton();
            tsbBuscar = new ToolStripButton();
            tsbRefrescar = new ToolStripButton();
            tsbFiltrar = new ToolStripButton();
            panelBusqueda = new Panel();
            lblBuscarIntegrado = new Label();
            txtBuscar = new TextBox();
            btnLimpiarBusqueda = new Button();
            panelContenidoProductos = new Panel();
            dgvDatos = new DataGridView();
            colProductos = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colActiva = new DataGridViewCheckBoxColumn();
            panelNavegacion = new Panel();
            btnUltimo = new Button();
            btnSiguiente = new Button();
            btnAnterior = new Button();
            btnPrimero = new Button();
            txtCantidadPaginas = new TextBox();
            label2 = new Label();
            label1 = new Label();
            cboPaginas = new ComboBox();
            panelEncabezado.SuspendLayout();
            topTS.SuspendLayout();
            panelBusqueda.SuspendLayout();
            panelContenidoProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            panelNavegacion.SuspendLayout();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(36, 37, 42);
            panelEncabezado.Controls.Add(lblTituloProductos);
            panelEncabezado.Controls.Add(lblSubtituloProductos);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(1040, 115);
            panelEncabezado.TabIndex = 4;
            // 
            // lblTituloProductos
            // 
            lblTituloProductos.AutoSize = true;
            lblTituloProductos.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTituloProductos.ForeColor = Color.White;
            lblTituloProductos.Location = new Point(30, 20);
            lblTituloProductos.Name = "lblTituloProductos";
            lblTituloProductos.Size = new Size(292, 37);
            lblTituloProductos.TabIndex = 0;
            lblTituloProductos.Text = "Gestión de productos";
            // 
            // lblSubtituloProductos
            // 
            lblSubtituloProductos.AutoSize = true;
            lblSubtituloProductos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtituloProductos.ForeColor = Color.FromArgb(237, 146, 81);
            lblSubtituloProductos.Location = new Point(33, 72);
            lblSubtituloProductos.Name = "lblSubtituloProductos";
            lblSubtituloProductos.Size = new Size(256, 15);
            lblSubtituloProductos.TabIndex = 1;
            lblSubtituloProductos.Text = "HAMBURGUESERÍA | PROYECTO SEMINARIO";
            // 
            // topTS
            // 
            topTS.AutoSize = false;
            topTS.BackColor = Color.FromArgb(246, 243, 238);
            topTS.GripStyle = ToolStripGripStyle.Hidden;
            topTS.ImageScalingSize = new Size(20, 20);
            topTS.Items.AddRange(new ToolStripItem[] { tsbAgregar, tsbEditar, tsbBorrar, tsbActivar, tsbBuscar, tsbRefrescar, tsbFiltrar });
            topTS.Location = new Point(0, 115);
            topTS.Name = "topTS";
            topTS.Padding = new Padding(25, 6, 0, 6);
            topTS.RenderMode = ToolStripRenderMode.System;
            topTS.Size = new Size(1040, 64);
            topTS.TabIndex = 3;
            // 
            // tsbAgregar
            // 
            tsbAgregar.AutoSize = false;
            tsbAgregar.BackColor = Color.FromArgb(154, 41, 38);
            tsbAgregar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbAgregar.ForeColor = Color.White;
            tsbAgregar.Margin = new Padding(3, 0, 5, 0);
            tsbAgregar.Name = "tsbAgregar";
            tsbAgregar.Size = new Size(94, 38);
            tsbAgregar.Text = "Agregar";
            tsbAgregar.ToolTipText = "Agregar";
            tsbAgregar.Click += tsbAgregar_Click;
            // 
            // tsbEditar
            // 
            tsbEditar.AutoSize = false;
            tsbEditar.BackColor = Color.FromArgb(154, 41, 38);
            tsbEditar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbEditar.ForeColor = Color.White;
            tsbEditar.Margin = new Padding(3, 0, 5, 0);
            tsbEditar.Name = "tsbEditar";
            tsbEditar.Size = new Size(94, 38);
            tsbEditar.Text = "Editar";
            tsbEditar.ToolTipText = "Editar";
            tsbEditar.Click += tsbEditar_Click;
            // 
            // tsbBorrar
            // 
            tsbBorrar.AutoSize = false;
            tsbBorrar.BackColor = Color.FromArgb(154, 41, 38);
            tsbBorrar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbBorrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbBorrar.ForeColor = Color.White;
            tsbBorrar.Margin = new Padding(3, 0, 5, 0);
            tsbBorrar.Name = "tsbBorrar";
            tsbBorrar.Size = new Size(110, 38);
            tsbBorrar.Text = "Desactivar";
            tsbBorrar.ToolTipText = "Desactivar";
            tsbBorrar.Click += tsbDesactivar_Click;
            // 
            // tsbActivar
            // 
            tsbActivar.AutoSize = false;
            tsbActivar.BackColor = Color.FromArgb(154, 41, 38);
            tsbActivar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbActivar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbActivar.ForeColor = Color.White;
            tsbActivar.Margin = new Padding(3, 0, 5, 0);
            tsbActivar.Name = "tsbActivar";
            tsbActivar.Size = new Size(94, 38);
            tsbActivar.Text = "Activar";
            tsbActivar.ToolTipText = "Activar";
            tsbActivar.Click += tsbActivar_Click;
            // 
            // tsbBuscar
            // 
            tsbBuscar.AutoSize = false;
            tsbBuscar.BackColor = Color.FromArgb(190, 72, 46);
            tsbBuscar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbBuscar.ForeColor = Color.White;
            tsbBuscar.Margin = new Padding(3, 0, 5, 0);
            tsbBuscar.Name = "tsbBuscar";
            tsbBuscar.Size = new Size(94, 38);
            tsbBuscar.Text = "Buscar";
            tsbBuscar.ToolTipText = "Buscar";
            tsbBuscar.Visible = false;
            tsbBuscar.Click += tsbBuscar_Click;
            // 
            // tsbRefrescar
            // 
            tsbRefrescar.AutoSize = false;
            tsbRefrescar.BackColor = Color.FromArgb(190, 72, 46);
            tsbRefrescar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbRefrescar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbRefrescar.ForeColor = Color.White;
            tsbRefrescar.Margin = new Padding(3, 0, 5, 0);
            tsbRefrescar.Name = "tsbRefrescar";
            tsbRefrescar.Size = new Size(110, 38);
            tsbRefrescar.Text = "Actualizar";
            tsbRefrescar.ToolTipText = "Actualizar";
            tsbRefrescar.Click += tsbRefrescar_Click;
            // 
            // tsbFiltrar
            // 
            tsbFiltrar.AutoSize = false;
            tsbFiltrar.BackColor = Color.FromArgb(119, 119, 119);
            tsbFiltrar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbFiltrar.Enabled = false;
            tsbFiltrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tsbFiltrar.ForeColor = Color.White;
            tsbFiltrar.Margin = new Padding(3, 0, 5, 0);
            tsbFiltrar.Name = "tsbFiltrar";
            tsbFiltrar.Size = new Size(94, 38);
            tsbFiltrar.Text = "Filtrar";
            tsbFiltrar.ToolTipText = "Filtro pendiente de implementar";
            tsbFiltrar.Visible = false;
            // 
            // panelBusqueda
            // 
            panelBusqueda.BackColor = Color.FromArgb(246, 243, 238);
            panelBusqueda.Controls.Add(lblBuscarIntegrado);
            panelBusqueda.Controls.Add(txtBuscar);
            panelBusqueda.Controls.Add(btnLimpiarBusqueda);
            panelBusqueda.Dock = DockStyle.Top;
            panelBusqueda.Location = new Point(0, 179);
            panelBusqueda.Name = "panelBusqueda";
            panelBusqueda.Size = new Size(1040, 82);
            panelBusqueda.TabIndex = 2;
            // 
            // lblBuscarIntegrado
            // 
            lblBuscarIntegrado.AutoSize = true;
            lblBuscarIntegrado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuscarIntegrado.ForeColor = Color.FromArgb(55, 50, 47);
            lblBuscarIntegrado.Location = new Point(29, 7);
            lblBuscarIntegrado.Name = "lblBuscarIntegrado";
            lblBuscarIntegrado.Size = new Size(200, 19);
            lblBuscarIntegrado.TabIndex = 0;
            lblBuscarIntegrado.Text = "Buscar producto o categoría";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Font = new Font("Segoe UI", 11F);
            txtBuscar.Location = new Point(29, 34);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Escribí el nombre del producto o categoría...";
            txtBuscar.Size = new Size(1530, 27);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLimpiarBusqueda.BackColor = Color.FromArgb(225, 219, 214);
            btnLimpiarBusqueda.Cursor = Cursors.Hand;
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.FlatStyle = FlatStyle.Flat;
            btnLimpiarBusqueda.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiarBusqueda.ForeColor = Color.FromArgb(45, 35, 30);
            btnLimpiarBusqueda.Location = new Point(1580, 31);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new Size(120, 35);
            btnLimpiarBusqueda.TabIndex = 1;
            btnLimpiarBusqueda.Text = "Limpiar";
            btnLimpiarBusqueda.UseVisualStyleBackColor = false;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // panelContenidoProductos
            // 
            panelContenidoProductos.BackColor = Color.FromArgb(246, 243, 238);
            panelContenidoProductos.Controls.Add(dgvDatos);
            panelContenidoProductos.Dock = DockStyle.Fill;
            panelContenidoProductos.Location = new Point(0, 261);
            panelContenidoProductos.Name = "panelContenidoProductos";
            panelContenidoProductos.Padding = new Padding(26, 15, 26, 16);
            panelContenidoProductos.Size = new Size(1040, 375);
            panelContenidoProductos.TabIndex = 0;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(251, 248, 245);
            dgvDatos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.BackgroundColor = Color.White;
            dgvDatos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(139, 43, 39);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(139, 43, 39);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDatos.ColumnHeadersHeight = 45;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { colProductos, colCategoria, colPrecio, colActiva });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(45, 43, 42);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(244, 217, 210);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(60, 35, 32);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDatos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDatos.Dock = DockStyle.Fill;
            dgvDatos.EnableHeadersVisualStyles = false;
            dgvDatos.GridColor = Color.FromArgb(231, 226, 222);
            dgvDatos.Location = new Point(26, 15);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.RowTemplate.Height = 36;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(988, 344);
            dgvDatos.TabIndex = 0;
            // 
            // colProductos
            // 
            colProductos.FillWeight = 170F;
            colProductos.HeaderText = "Producto";
            colProductos.Name = "colProductos";
            colProductos.ReadOnly = true;
            colProductos.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colCategoria
            // 
            colCategoria.HeaderText = "Categoría";
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            colCategoria.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPrecio
            // 
            colPrecio.FillWeight = 65F;
            colPrecio.HeaderText = "Precio";
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            colPrecio.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colActiva
            // 
            colActiva.FillWeight = 45F;
            colActiva.HeaderText = "Activo";
            colActiva.Name = "colActiva";
            colActiva.ReadOnly = true;
            // 
            // panelNavegacion
            // 
            panelNavegacion.BackColor = Color.FromArgb(235, 230, 225);
            panelNavegacion.Controls.Add(btnUltimo);
            panelNavegacion.Controls.Add(btnSiguiente);
            panelNavegacion.Controls.Add(btnAnterior);
            panelNavegacion.Controls.Add(btnPrimero);
            panelNavegacion.Controls.Add(txtCantidadPaginas);
            panelNavegacion.Controls.Add(label2);
            panelNavegacion.Controls.Add(label1);
            panelNavegacion.Controls.Add(cboPaginas);
            panelNavegacion.Dock = DockStyle.Bottom;
            panelNavegacion.Location = new Point(0, 636);
            panelNavegacion.Name = "panelNavegacion";
            panelNavegacion.Size = new Size(1040, 84);
            panelNavegacion.TabIndex = 1;
            // 
            // btnUltimo
            // 
            btnUltimo.BackColor = Color.White;
            btnUltimo.Cursor = Cursors.Hand;
            btnUltimo.FlatAppearance.BorderSize = 0;
            btnUltimo.FlatStyle = FlatStyle.Flat;
            btnUltimo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnUltimo.ForeColor = Color.FromArgb(139, 43, 39);
            btnUltimo.Location = new Point(636, 20);
            btnUltimo.Name = "btnUltimo";
            btnUltimo.Size = new Size(72, 42);
            btnUltimo.TabIndex = 0;
            btnUltimo.Text = ">|";
            btnUltimo.UseVisualStyleBackColor = false;
            btnUltimo.Click += btnUltimo_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.BackColor = Color.White;
            btnSiguiente.Cursor = Cursors.Hand;
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.FlatStyle = FlatStyle.Flat;
            btnSiguiente.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSiguiente.ForeColor = Color.FromArgb(139, 43, 39);
            btnSiguiente.Location = new Point(554, 20);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(72, 42);
            btnSiguiente.TabIndex = 1;
            btnSiguiente.Text = ">";
            btnSiguiente.UseVisualStyleBackColor = false;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // btnAnterior
            // 
            btnAnterior.BackColor = Color.White;
            btnAnterior.Cursor = Cursors.Hand;
            btnAnterior.FlatAppearance.BorderSize = 0;
            btnAnterior.FlatStyle = FlatStyle.Flat;
            btnAnterior.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAnterior.ForeColor = Color.FromArgb(139, 43, 39);
            btnAnterior.Location = new Point(472, 20);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(72, 42);
            btnAnterior.TabIndex = 2;
            btnAnterior.Text = "<";
            btnAnterior.UseVisualStyleBackColor = false;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // btnPrimero
            // 
            btnPrimero.BackColor = Color.White;
            btnPrimero.Cursor = Cursors.Hand;
            btnPrimero.FlatAppearance.BorderSize = 0;
            btnPrimero.FlatStyle = FlatStyle.Flat;
            btnPrimero.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPrimero.ForeColor = Color.FromArgb(139, 43, 39);
            btnPrimero.Location = new Point(390, 20);
            btnPrimero.Name = "btnPrimero";
            btnPrimero.Size = new Size(72, 42);
            btnPrimero.TabIndex = 3;
            btnPrimero.Text = "|<";
            btnPrimero.UseVisualStyleBackColor = false;
            btnPrimero.Click += btnPrimero_Click;
            // 
            // txtCantidadPaginas
            // 
            txtCantidadPaginas.Enabled = false;
            txtCantidadPaginas.Font = new Font("Segoe UI", 10F);
            txtCantidadPaginas.Location = new Point(215, 27);
            txtCantidadPaginas.Name = "txtCantidadPaginas";
            txtCantidadPaginas.ReadOnly = true;
            txtCantidadPaginas.Size = new Size(72, 25);
            txtCantidadPaginas.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(182, 31);
            label2.Name = "label2";
            label2.Size = new Size(24, 19);
            label2.TabIndex = 5;
            label2.Text = "de";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(55, 50, 47);
            label1.Location = new Point(30, 31);
            label1.Name = "label1";
            label1.Size = new Size(55, 19);
            label1.TabIndex = 6;
            label1.Text = "Página";
            // 
            // cboPaginas
            // 
            cboPaginas.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaginas.Font = new Font("Segoe UI", 10F);
            cboPaginas.Location = new Point(92, 27);
            cboPaginas.Name = "cboPaginas";
            cboPaginas.Size = new Size(76, 25);
            cboPaginas.TabIndex = 7;
            // 
            // frmProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 238);
            ClientSize = new Size(1040, 720);
            Controls.Add(panelContenidoProductos);
            Controls.Add(panelNavegacion);
            Controls.Add(panelBusqueda);
            Controls.Add(topTS);
            Controls.Add(panelEncabezado);
            Name = "frmProductos";
            Text = "Gestión de productos";
            Load += frmProductos_Load;
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            topTS.ResumeLayout(false);
            topTS.PerformLayout();
            panelBusqueda.ResumeLayout(false);
            panelBusqueda.PerformLayout();
            panelContenidoProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            panelNavegacion.ResumeLayout(false);
            panelNavegacion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolStrip topTS;
        private ToolStripButton tsbAgregar;
        private ToolStripButton tsbBorrar;
        private ToolStripButton tsbEditar;
        private Panel panelNavegacion;
        private DataGridView dgvDatos;
        private Button btnUltimo;
        private Button btnSiguiente;
        private Button btnAnterior;
        private Button btnPrimero;
        private TextBox txtCantidadPaginas;
        private Label label2;
        private Label label1;
        private ComboBox cboPaginas;
        private ToolStripButton tsbFiltrar;
        private ToolStripButton tsbActivar;
        private ToolStripButton tsbBuscar;
        private ToolStripButton tsbRefrescar;
        private DataGridViewTextBoxColumn colProductos;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewCheckBoxColumn colActiva;
        private Panel panelEncabezado;
        private Label lblTituloProductos;
        private Label lblSubtituloProductos;
        private Panel panelContenidoProductos;
        private Panel panelBusqueda;
        private Label lblBuscarIntegrado;
        private TextBox txtBuscar;
        private Button btnLimpiarBusqueda;
    }
}
