using System;
using System.Globalization;
using System.Windows.Forms;
using ProyectoSeminario.Entidades.Entidades;

namespace ProyectoSeminario.Windows.Formularios
{
    public partial class frmDetalleVenta : Form
    {
        private readonly Venta _venta;
        private readonly CultureInfo _cultura = CultureInfo.GetCultureInfo("es-AR");

        public frmDetalleVenta(Venta venta)
        {
            _venta = venta ?? throw new ArgumentNullException(nameof(venta));
            InitializeComponent();
            CargarDetalle();
        }

        private void CargarDetalle()
        {
            Text = $"Detalle de venta N.º {_venta.VentaId}";
            lblNumero.Text = $"VENTA N.º {_venta.VentaId}";
            lblFechaValor.Text = _venta.FechaVenta.ToString("dd/MM/yyyy HH:mm");
            lblEmpleadoValor.Text = _venta.Empleado is null
                ? "Sin empleado"
                : $"{_venta.Empleado.Apellido}, {_venta.Empleado.Nombre}";
            lblEstadoValor.Text = _venta.Anulada ? "ANULADA" : "ACTIVA";
            lblEstadoValor.ForeColor = _venta.Anulada
                ? System.Drawing.Color.FromArgb(170, 46, 40)
                : System.Drawing.Color.FromArgb(35, 116, 75);

            dgvDetalle.Rows.Clear();
            foreach (var detalle in _venta.Detalles ?? new System.Collections.Generic.List<DetalleVenta>())
            {
                dgvDetalle.Rows.Add(
                    detalle.Producto?.Nombre ?? $"Producto N.º {detalle.ProductoId}",
                    detalle.Cantidad,
                    detalle.PrecioUnitario.ToString("C2", _cultura),
                    detalle.Subtotal.ToString("C2", _cultura));
            }

            lblTotalValor.Text = _venta.Total.ToString("C2", _cultura);
            dgvDetalle.ClearSelection();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
