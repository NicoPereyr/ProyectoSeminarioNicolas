using Microsoft.Extensions.DependencyInjection;
using ProyectoSeminario.Entidades.Entidades;
using ProyectoSeminario.Servicios.Interfaces;

namespace ProyectoSeminario.Windows.Formularios
{
    public partial class frmCategoriasAE : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IServiciosCategorias _servicio;
        private Categoria? categoria;

        public frmCategoriasAE(IServiceProvider? serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider
                ?? throw new ApplicationException("Dependencias no cargadas");
            _servicio = _serviceProvider.GetService<IServiciosCategorias>()
                ?? throw new ApplicationException("Servicio de categorías no disponible");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            bool esEdicion = categoria != null;
            lblTituloAE.Text = esEdicion ? "Editar categoría" : "Agregar categoría";
            lblSubtituloAE.Text = esEdicion
                ? "MODIFICÁ LOS DATOS DE LA CATEGORÍA"
                : "REGISTRÁ UNA NUEVA CATEGORÍA";
            Text = lblTituloAE.Text;

            if (esEdicion)
                txtNombreCategoria.Text = categoria!.NombreCategoria;

            txtNombreCategoria.Select();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;

            if (categoria is null)
            {
                categoria = new Categoria
                {
                    Activa = true
                };
            }

            categoria.NombreCategoria = txtNombreCategoria.Text.Trim();
            // Al editar se conserva Activa, aunque la categoría esté desactivada.
            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidarDatos()
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
            {
                errorProvider1.SetError(txtNombreCategoria, "Ingresá el nombre de la categoría.");
                txtNombreCategoria.Focus();
                return false;
            }
            return true;
        }

        public void SetCategoria(Categoria categoria)
        {
            this.categoria = categoria;
        }

        public Categoria? GetCategoria() => categoria;

        public void SetCategoriaDto(Categoria categoriaDto)
        {
            categoria = new Categoria
            {
                CategoriaId = categoriaDto.CategoriaId,
                NombreCategoria = categoriaDto.NombreCategoria,
                Activa = categoriaDto.Activa
            };
        }
    }
}
