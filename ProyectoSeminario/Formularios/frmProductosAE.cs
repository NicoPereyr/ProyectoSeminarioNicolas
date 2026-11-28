using Microsoft.Extensions.DependencyInjection;
using ProyectoSeminario.Entidades.Dtos;
using ProyectoSeminario.Entidades.Entidades;
using ProyectoSeminario.Servicios.Interfaces;
using ProyectoSeminario.Windows.Helpers;

namespace ProyectoSeminario.Windows.Formularios
{
    public partial class frmProductosAE : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IServiciosProductos _servicio;
        private Producto? producto;

        public frmProductosAE(IServiceProvider? serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider
                ?? throw new ApplicationException("Dependencias no cargadas");
            _servicio = _serviceProvider.GetRequiredService<IServiciosProductos>();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CombosHelper.CargarComboCategorias(ref cboCategorias, _serviceProvider);

            if (producto != null)
            {
                lblTituloAE.Text = "Editar producto";
                Text = "Editar producto";
                txtNombre.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion ?? string.Empty;
                txtPrecio.Text = producto.PrecioVenta.ToString("N2");
                cboCategorias.SelectedValue = producto.CategoriaId;
            }
            else
            {
                lblTituloAE.Text = "Agregar producto";
                Text = "Agregar producto";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            // Al editar mantenemos la entidad y su Imagen original,
            // aunque este formulario ya no muestre ni cargue imágenes.
            producto ??= new Producto { Imagen = string.Empty };
            producto.Nombre = txtNombre.Text.Trim();
            producto.Descripcion = txtDescripcion.Text.Trim();
            producto.PrecioVenta = decimal.Parse(txtPrecio.Text);
            producto.CategoriaId = (int)cboCategorias.SelectedValue!;

            // Evitamos adjuntar una categoría obtenida desde otro contexto.
            producto.Categoria = null;

            // Solo los productos nuevos se crean activos; al editar se conserva su estado.
            if (producto.ProductoId == 0)
                producto.Activo = true;

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidarDatos()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre del producto es obligatorio.");
                valido = false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out var precio) || precio < 0)
            {
                errorProvider1.SetError(txtPrecio, "Ingresá un precio válido, igual o mayor que cero.");
                valido = false;
            }

            if (cboCategorias.SelectedValue is not int categoriaId || categoriaId <= 0)
            {
                errorProvider1.SetError(cboCategorias, "Seleccioná una categoría.");
                valido = false;
            }

            return valido;
        }

        public void SetProducto(Producto producto)
        {
            this.producto = producto;
        }

        public Producto? GetProducto()
        {
            return producto;
        }

        public void SetProductoDto(ProductoListDto productoDto)
        {
            // Recuperamos el registro existente para conservar Activo e Imagen
            // aunque ya no editemos imágenes en este formulario.
            var existente = _servicio.GetProductoPorId(productoDto.ProductoId);

            producto = new Producto
            {
                ProductoId = productoDto.ProductoId,
                Nombre = productoDto.Nombre,
                Descripcion = productoDto.Descripcion,
                PrecioVenta = productoDto.PrecioVenta,
                Imagen = existente?.Imagen ?? string.Empty,
                CategoriaId = productoDto.CategoriaId,
                Activo = existente?.Activo ?? true
            };
        }
    }
}
