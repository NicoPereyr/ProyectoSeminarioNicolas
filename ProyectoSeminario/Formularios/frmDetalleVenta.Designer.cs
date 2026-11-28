using System.Drawing;
using System.Windows.Forms;

namespace ProyectoSeminario.Windows.Formularios
{
    partial class frmDetalleVenta
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel panelEncabezado = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Panel panelInformacion = null!;
        private Label lblNumero = null!;
        private Label lblFecha = null!;
        private Label lblFechaValor = null!;
        private Label lblEmpleado = null!;
        private Label lblEmpleadoValor = null!;
        private Label lblEstado = null!;
        private Label lblEstadoValor = null!;
        private Panel panelTabla = null!;
        private DataGridView dgvDetalle = null!;
        private DataGridViewTextBoxColumn colProducto = null!;
        private DataGridViewTextBoxColumn colCantidad = null!;
        private DataGridViewTextBoxColumn colPrecio = null!;
        private DataGridViewTextBoxColumn colSubtotal = null!;
        private Panel panelPie = null!;
        private Label lblTotalTexto = null!;
        private Label lblTotalValor = null!;
        private Button btnCerrar = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            panelInformacion = new Panel();
            lblNumero = new Label();
            lblFecha = new Label();
            lblFechaValor = new Label();
            lblEmpleado = new Label();
            lblEmpleadoValor = new Label();
            lblEstado = new Label();
            lblEstadoValor = new Label();
            panelTabla = new Panel();
            dgvDetalle = new DataGridView();
            colProducto = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            panelPie = new Panel();
            lblTotalTexto = new Label();
            lblTotalValor = new Label();
            btnCerrar = new Button();

            panelEncabezado.SuspendLayout();
            panelInformacion.SuspendLayout();
            panelTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            panelPie.SuspendLayout();
            SuspendLayout();

            // Encabezado
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Height = 112;
            panelEncabezado.BackColor = Color.FromArgb(36, 37, 42);
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Controls.Add(lblSubtitulo);

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(30, 23);
            lblTitulo.Text = "Detalle de venta";

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtitulo.ForeColor = Color.FromArgb(240, 151, 81);
            lblSubtitulo.Location = new Point(32, 75);
            lblSubtitulo.Text = "HAMBURGUESERÍA | PROYECTO SEMINARIO";

            // Información de la venta
            panelInformacion.Dock = DockStyle.Top;
            panelInformacion.Height = 148;
            panelInformacion.BackColor = Color.FromArgb(246, 243, 238);
            panelInformacion.Controls.AddRange(new Control[] {
                lblNumero, lblFecha, lblFechaValor, lblEmpleado, lblEmpleadoValor,
                lblEstado, lblEstadoValor
            });

            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblNumero.ForeColor = Color.FromArgb(139, 43, 39);
            lblNumero.Location = new Point(32, 15);
            lblNumero.Text = "VENTA N.º";

            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFecha.Location = new Point(34, 64);
            lblFecha.Text = "Fecha:";
            lblFechaValor.AutoSize = true;
            lblFechaValor.Font = new Font("Segoe UI", 10F);
            lblFechaValor.Location = new Point(111, 64);

            lblEmpleado.AutoSize = true;
            lblEmpleado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmpleado.Location = new Point(34, 100);
            lblEmpleado.Text = "Empleado:";
            lblEmpleadoValor.AutoSize = true;
            lblEmpleadoValor.Font = new Font("Segoe UI", 10F);
            lblEmpleadoValor.Location = new Point(135, 100);

            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEstado.Location = new Point(525, 64);
            lblEstado.Text = "Estado:";
            lblEstadoValor.AutoSize = true;
            lblEstadoValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEstadoValor.Location = new Point(602, 64);

            // Tabla central
            panelTabla.Dock = DockStyle.Fill;
            panelTabla.BackColor = Color.FromArgb(246, 243, 238);
            panelTabla.Padding = new Padding(28, 4, 28, 14);
            panelTabla.Controls.Add(dgvDetalle);

            dgvDetalle.Dock = DockStyle.Fill;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.BorderStyle = BorderStyle.None;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.MultiSelect = false;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.EnableHeadersVisualStyles = false;
            dgvDetalle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDetalle.ColumnHeadersHeight = 44;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalle.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(139, 43, 39);
            dgvDetalle.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetalle.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(139, 43, 39);
            dgvDetalle.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvDetalle.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvDetalle.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvDetalle.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 213, 203);
            dgvDetalle.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDetalle.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(251, 247, 244);
            dgvDetalle.RowTemplate.Height = 33;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { colProducto, colCantidad, colPrecio, colSubtotal });

            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.FillWeight = 190F;
            colProducto.SortMode = DataGridViewColumnSortMode.NotSortable;
            colCantidad.HeaderText = "Cantidad";
            colCantidad.Name = "colCantidad";
            colCantidad.FillWeight = 70F;
            colCantidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            colPrecio.HeaderText = "Precio unitario";
            colPrecio.Name = "colPrecio";
            colPrecio.FillWeight = 110F;
            colPrecio.SortMode = DataGridViewColumnSortMode.NotSortable;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.FillWeight = 110F;
            colSubtotal.SortMode = DataGridViewColumnSortMode.NotSortable;

            // Pie con total y botón
            panelPie.Dock = DockStyle.Bottom;
            panelPie.Height = 112;
            panelPie.BackColor = Color.FromArgb(235, 230, 225);
            panelPie.Controls.AddRange(new Control[] { lblTotalTexto, lblTotalValor, btnCerrar });

            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalTexto.Location = new Point(32, 22);
            lblTotalTexto.Text = "TOTAL:";

            lblTotalValor.AutoSize = true;
            lblTotalValor.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTotalValor.ForeColor = Color.FromArgb(139, 43, 39);
            lblTotalValor.Location = new Point(128, 16);
            lblTotalValor.Text = "$ 0,00";

            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.BackColor = Color.FromArgb(139, 43, 39);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrar.Location = new Point(642, 45);
            btnCerrar.Size = new Size(128, 43);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Name = "btnCerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;

            // Ventana
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 243, 238);
            ClientSize = new Size(800, 660);
            Controls.Add(panelTabla);
            Controls.Add(panelPie);
            Controls.Add(panelInformacion);
            Controls.Add(panelEncabezado);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "frmDetalleVenta";
            Text = "Detalle de venta";

            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelInformacion.ResumeLayout(false);
            panelInformacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            panelTabla.ResumeLayout(false);
            panelPie.ResumeLayout(false);
            panelPie.PerformLayout();
            ResumeLayout(false);
        }
    }
}
