using Microsoft.Extensions.DependencyInjection;
using ProyectoSeminario.Entidades.Entidades;
using ProyectoSeminario.Servicios.Interfaces;

namespace ProyectoSeminario.Windows.Formularios
{
    public partial class frmEmpleadosAE : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IServiciosEmpleados _servicio;
        private Empleado? empleado;

        public frmEmpleadosAE(IServiceProvider? serviceProvider)
        {
            InitializeComponent();

            _serviceProvider = serviceProvider
                ?? throw new ApplicationException("Dependencias no cargadas");
            _servicio = _serviceProvider.GetService<IServiciosEmpleados>()
                ?? throw new ApplicationException("Servicio de empleados no disponible");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            bool esEdicion = empleado is not null;
            lblTituloAE.Text = esEdicion ? "Editar empleado" : "Agregar empleado";
            lblSubtituloAE.Text = esEdicion
                ? "MODIFICÁ LOS DATOS DEL EMPLEADO"
                : "COMPLETÁ LOS DATOS DEL NUEVO EMPLEADO";
            Text = lblTituloAE.Text;

            if (esEdicion)
            {
                txtNombre.Text = empleado!.Nombre;
                txtApellido.Text = empleado.Apellido;
                txtDocumento.Text = empleado.Documento.ToString();
                txtPorcentajeComision.Text = empleado.PorcentajeComision.ToString();
                cboSexo.SelectedItem = empleado.Sexo ? "Hombre" : "Mujer";
            }
            else
            {
                cboSexo.SelectedIndex = -1;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;

            // Los datos se actualizan únicamente después de validar todo.
            // Para un empleado existente se conserva su estado Activo.
            if (empleado is null)
                empleado = new Empleado { Activo = true };

            empleado.Nombre = txtNombre.Text.Trim();
            empleado.Apellido = txtApellido.Text.Trim();
            empleado.Documento = int.Parse(txtDocumento.Text.Trim());
            empleado.PorcentajeComision = int.Parse(txtPorcentajeComision.Text.Trim());
            empleado.Sexo = cboSexo.SelectedItem?.ToString() == "Hombre";

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidarDatos()
        {
            bool valido = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre del empleado es obligatorio.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errorProvider1.SetError(txtApellido, "El apellido del empleado es obligatorio.");
                valido = false;
            }

            string documento = txtDocumento.Text.Trim();
            if (documento.Length != 8 ||
                !documento.All(char.IsDigit) ||
                !int.TryParse(documento, out _))
            {
                errorProvider1.SetError(txtDocumento, "El documento debe tener exactamente 8 dígitos.");
                valido = false;
            }

            if (!int.TryParse(txtPorcentajeComision.Text.Trim(), out int comision) ||
                comision < 0 || comision > 100)
            {
                errorProvider1.SetError(txtPorcentajeComision, "Ingresá una comisión entre 0 y 100.");
                valido = false;
            }

            if (cboSexo.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboSexo, "Seleccioná Hombre o Mujer.");
                valido = false;
            }

            return valido;
        }

        public void SetEmpleado(Empleado empleado)
        {
            this.empleado = empleado;
        }

        public Empleado? GetEmpleado() => empleado;

        public void SetEmpleadoDto(Empleado empleadoDto)
        {
            empleado = new Empleado
            {
                EmpleadoId = empleadoDto.EmpleadoId,
                Nombre = empleadoDto.Nombre,
                Apellido = empleadoDto.Apellido,
                Documento = empleadoDto.Documento,
                PorcentajeComision = empleadoDto.PorcentajeComision,
                Sexo = empleadoDto.Sexo,
                Activo = empleadoDto.Activo
            };
        }
    }
}
