using Microsoft.Extensions.DependencyInjection;
using ProyectoSeminario.Servicios.Interfaces;
using System.Globalization;
using FormsPlot = ScottPlot.WinForms.FormsPlot;

namespace ProyectoSeminario.Windows.Formularios
{
    // Los controles del dashboard se crean aquí, separados del Designer.
    public partial class frmMenuPrincipal
    {
        private Button? btnInicioModerno;
        private Panel? panelInicioModerno;
        private static readonly Color Fondo = Color.FromArgb(246, 243, 238);
        private static readonly Color Oscuro = Color.FromArgb(36, 37, 42);
        private static readonly Color Bordo = Color.FromArgb(139, 43, 39);
        private const int AnchoMenu = 230;
        private const int AltoBarra = 52;

        private void AplicarEstiloModerno()
        {
            SuspendLayout();
            ClientSize = new Size(1280, 780);
            MinimumSize = new Size(1050, 690);
            BackColor = Fondo;
            BackgroundImage = null;
            Text = "Hamburguesería - Proyecto Seminario";

            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.FromArgb(25, 26, 30);
            panel1.Location = Point.Empty;
            panel1.Size = new Size(AnchoMenu, ClientSize.Height);

            barraTitulo.Dock = DockStyle.None;
            barraTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            barraTitulo.BackColor = Oscuro;
            barraTitulo.Location = new Point(AnchoMenu, 0);
            barraTitulo.Size = new Size(ClientSize.Width - AnchoMenu, AltoBarra);
            panelContenedorPrincipal.Visible = false;

            ConfigurarBotonMenu(btnOrdenes, "Nueva venta", 176);
            ConfigurarBotonMenu(btnHistorialVentas, "Historial de ventas", 232);
            ConfigurarBotonMenu(btnProductos, "Productos", 288);
            ConfigurarBotonMenu(btnCategorias, "Categorías", 344);
            ConfigurarBotonMenu(btnEmpleados, "Empleados", 400);
            btnCombos.Visible = false; // No tenía evento asociado en la versión original.

            panel1.Controls.Add(new Label
            {
                Name = "lblMarcaModerna",
                Text = "HAMBURGUESERÍA",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(10, 29),
                Size = new Size(220, 38),
                TextAlign = ContentAlignment.MiddleLeft
            });
            panel1.Controls.Add(new Label
            {
                Name = "lblSubtituloModerno",
                Text = "PROYECTO SEMINARIO",
                ForeColor = Color.FromArgb(237, 146, 81),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(19, 70),
                Size = new Size(200, 26)
            });

            btnInicioModerno = new Button { Name = "btnInicioModerno" };
            ConfigurarBotonMenu(btnInicioModerno, "Inicio", 120);
            btnInicioModerno.Click += (_, _) => MostrarInicioModerno();
            panel1.Controls.Add(btnInicioModerno);

            // Conservamos los botones originales y, por lo tanto, sus eventos Click.
            foreach (var picture in new[] { btnMinimizar, btnMaximizar, btnRestaurar, btnCerrar })
            {
                picture.Parent = barraTitulo;
                picture.BackColor = Color.Transparent;
                picture.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                picture.Size = new Size(25, 25);
                picture.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            btnMinimizar.Location = new Point(barraTitulo.Width - 137, 13);
            btnMaximizar.Location = new Point(barraTitulo.Width - 102, 13);
            btnRestaurar.Location = btnMaximizar.Location;
            btnCerrar.Location = new Point(barraTitulo.Width - 47, 13);
            btnRestaurar.Visible = false;

            barraTitulo.Controls.Add(new Label
            {
                Text = "Panel de gestión",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 11),
                Size = new Size(260, 28)
            });

            panelFormHijo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelFormHijo.AutoSize = false;
            panelFormHijo.Location = new Point(AnchoMenu, AltoBarra);
            panelFormHijo.Size = new Size(ClientSize.Width - AnchoMenu, ClientSize.Height - AltoBarra);
            panelFormHijo.BackColor = Fondo;
            panelFormHijo.Visible = true;

            Resize += (_, _) =>
            {
                panel1.Height = ClientSize.Height;
                barraTitulo.Width = Math.Max(0, ClientSize.Width - AnchoMenu);
                panelFormHijo.Size = new Size(Math.Max(0, ClientSize.Width - AnchoMenu),
                    Math.Max(0, ClientSize.Height - AltoBarra));
            };

            ResumeLayout(true);
            MostrarInicioModerno();
        }

        private void ConfigurarBotonMenu(Button boton, string texto, int y)
        {
            boton.Parent = panel1;
            boton.Location = new Point(10, y);
            boton.Size = new Size(210, 48);
            boton.Text = "   " + texto;
            boton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            boton.ForeColor = Color.FromArgb(238, 238, 238);
            boton.BackColor = Oscuro;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Bordo;
            boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(104, 32, 30);
            boton.Image = null;
            boton.TextAlign = ContentAlignment.MiddleLeft;
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;
        }

        private void MostrarInicioModerno()
        {
            // El método AbrirFormularioEnPanel elimina el primer control; conservamos un único panel raíz.
            while (panelFormHijo.Controls.Count > 0)
                panelFormHijo.Controls[0].Dispose();

            panelInicioModerno = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Fondo };
            var contenido = new Panel
            {
                Name = "panelContenidoDashboard",
                Location = new Point(25, 0),
                Size = new Size(Math.Max(735, panelFormHijo.ClientSize.Width - 50), 1060),
                BackColor = Fondo
            };
            panelInicioModerno.Controls.Add(contenido);

            // Una sola columna virtual que se ensancha con la ventana; scroll vertical en alturas pequeñas.
            panelInicioModerno.Resize += (_, _) =>
            {
                if (contenido.IsDisposed) return;
                int ancho = Math.Max(735, panelInicioModerno.ClientSize.Width - 50);
                if (contenido.Width != ancho) contenido.Width = ancho;
            };

            contenido.Controls.Add(new Label
            {
                Text = "Bienvenido a Hamburguesería",
                AutoEllipsis = true,
                Location = new Point(0, 25),
                Size = new Size(contenido.Width, 49),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 37, 37)
            });
            contenido.Controls.Add(new Label
            {
                Text = "Gestioná las ventas, los productos y tu equipo desde un solo lugar.",
                AutoEllipsis = true,
                Location = new Point(3, 82),
                Size = new Size(contenido.Width - 3, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(98, 95, 92)
            });

            string ventasHoyTexto = "No disponible";
            string cantidadVentasTexto = "No disponible";
            string productosActivosTexto = "No disponible";
            try
            {
                var servicioVentas = _serviceProvider!.GetRequiredService<IServiciosVentas>();
                var servicioProductos = _serviceProvider.GetRequiredService<IServiciosProductos>();
                var ventasActivas = servicioVentas.GetLista().Where(v => !v.Anulada).ToList();
                decimal ventasHoy = ventasActivas.Where(v => v.FechaVenta.Date == DateTime.Today).Sum(v => v.Total);
                ventasHoyTexto = ventasHoy.ToString("C2", CultureInfo.GetCultureInfo("es-AR"));
                cantidadVentasTexto = ventasActivas.Count.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
                productosActivosTexto = servicioProductos.GetLista(1, 1000, p => p.Activo)
                    .Count.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar las estadísticas del inicio:\n{ex.Message}",
                    "Estadísticas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            var tarjetas = new TableLayoutPanel
            {
                Name = "tarjetasDashboard",
                Location = new Point(0, 145),
                Size = new Size(contenido.Width, 112),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty,
                BackColor = Fondo
            };
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3334F));
            tarjetas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AgregarTarjeta(tarjetas, "VENTAS DEL DÍA", ventasHoyTexto, 0);
            AgregarTarjeta(tarjetas, "VENTAS REGISTRADAS", cantidadVentasTexto, 1);
            AgregarTarjeta(tarjetas, "PRODUCTOS ACTIVOS", productosActivosTexto, 2);
            contenido.Controls.Add(tarjetas);

            var analiticas = new TableLayoutPanel
            {
                Name = "analiticasDashboard",
                Location = new Point(0, 290),
                Size = new Size(contenido.Width, 350),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                BackColor = Fondo
            };
            analiticas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            analiticas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
            analiticas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            analiticas.Controls.Add(CrearPanelGraficoVentas(), 0, 0);
            analiticas.Controls.Add(CrearPanelRanking(), 1, 0);
            contenido.Controls.Add(analiticas);

            var banner = new Panel
            {
                Name = "panelBanner",
                Location = new Point(0, 674),
                Size = new Size(contenido.Width, 230),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(25, 15, 15)
            };
            ConfigurarBannerProporcional(banner);
            contenido.Controls.Add(banner);

            var botonNuevaVenta = new Button
            {
                Name = "btnNuevaVentaDashboard",
                Text = "Nueva venta",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(190, 68, 44),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(0, 942),
                Size = new Size(200, 48)
            };
            botonNuevaVenta.FlatAppearance.BorderSize = 0;
            botonNuevaVenta.Click += btnOrdenes_Click;
            contenido.Controls.Add(botonNuevaVenta);

            panelFormHijo.Controls.Add(panelInicioModerno);
            panelFormHijo.Visible = true;
        }

        // "Cover": llena el banner sin estirar ni deformar la imagen, recortando los bordes si hace falta.
        private static void ConfigurarBannerProporcional(Panel banner)
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "LogoHamburgueseria.png");
            if (!File.Exists(ruta))
            {
                banner.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "HAMBURGUESERÍA",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                });
                return;
            }
            Image imagen;
            try
            {
                // Se libera el archivo físico inmediatamente; no queda bloqueado por el formulario.
                using var temporal = Image.FromFile(ruta);
                imagen = new Bitmap(temporal);
            }
            catch
            {
                banner.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "HAMBURGUESERÍA",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                });
                return;
            }

            banner.Paint += (_, e) =>
            {
                if (banner.Width <= 0 || banner.Height <= 0) return;
                float escala = Math.Max((float)banner.Width / imagen.Width,
                    (float)banner.Height / imagen.Height);
                int ancho = (int)Math.Ceiling(imagen.Width * escala);
                int alto = (int)Math.Ceiling(imagen.Height * escala);
                var destino = new Rectangle((banner.Width - ancho) / 2, (banner.Height - alto) / 2, ancho, alto);
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(imagen, destino);
            };
            banner.Resize += (_, _) => banner.Invalidate();
            banner.Disposed += (_, _) => imagen.Dispose();
        }

        private Panel CrearPanelGraficoVentas()
        {
            var bloque = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), BackColor = Fondo };
            bloque.Controls.Add(new Label
            {
                Dock = DockStyle.Top,
                Height = 46,
                Text = "Ventas de la semana",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 37, 37)
            });
            var marco = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
            // Separar título y contenido en filas reales evita que se superpongan al cambiar el tamaño.
            bloque.Controls.Clear();
            var distribucion = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Fondo
            };
            distribucion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            distribucion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            distribucion.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Ventas de la semana",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 37, 37)
            }, 0, 0);
            distribucion.Controls.Add(marco, 0, 1);
            bloque.Controls.Add(distribucion);
            try
            {
                var servicioVentas = _serviceProvider!.GetRequiredService<IServiciosVentas>();
                var ventas = servicioVentas.GetLista().Where(v => !v.Anulada).ToList();
                DateTime hoy = DateTime.Today;
                int diasDesdeLunes = ((int)hoy.DayOfWeek + 6) % 7;
                DateTime lunes = hoy.AddDays(-diasDesdeLunes);
                string[] dias = { "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom" };
                double[] importes = new double[7];
                for (int i = 0; i < 7; i++)
                {
                    DateTime fecha = lunes.AddDays(i);
                    importes[i] = (double)ventas.Where(v => v.FechaVenta.Date == fecha.Date).Sum(v => v.Total);
                }
                var grafico = new FormsPlot { Dock = DockStyle.Fill };
                // Gráfico informativo: no permitir zoom ni desplazamiento accidental con el mouse.
                grafico.UserInputProcessor.Disable();
                grafico.Plot.Add.Bars(importes);
                ScottPlot.Tick[] etiquetas = new ScottPlot.Tick[7];
                for (int i = 0; i < 7; i++) etiquetas[i] = new ScottPlot.Tick(i, dias[i]);
                grafico.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(etiquetas);
                grafico.Plot.Axes.Margins(bottom: 0);
                marco.Controls.Add(grafico);
                grafico.Refresh();
            }
            catch (Exception ex)
            {
                marco.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    Text = $"No se pudo cargar el gráfico:\n{ex.Message}",
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                });
            }
            return bloque;
        }

        private Panel CrearPanelRanking()
        {
            var bloque = new Panel { Dock = DockStyle.Fill, Margin = new Padding(12, 0, 0, 0), BackColor = Fondo };
            bloque.Controls.Add(new Label
            {
                Dock = DockStyle.Top,
                Height = 46,
                Text = "Productos más vendidos",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 37, 37)
            });
            var panelRanking = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            // El ranking tiene su propia fila debajo del título, así no se recorta el primer producto.
            bloque.Controls.Clear();
            var distribucion = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Fondo
            };
            distribucion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            distribucion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            distribucion.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Productos más vendidos",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 37, 37)
            }, 0, 0);
            distribucion.Controls.Add(panelRanking, 0, 1);
            bloque.Controls.Add(distribucion);
            try
            {
                var servicioVentas = _serviceProvider!.GetRequiredService<IServiciosVentas>();
                var ranking = servicioVentas.GetLista().Where(v => !v.Anulada)
                    .SelectMany(v => v.Detalles)
                    .GroupBy(d => d.ProductoId)
                    .Select(g => new
                    {
                        Producto = g.First().Producto?.Nombre ?? "Producto sin nombre",
                        Cantidad = g.Sum(d => d.Cantidad)
                    })
                    .OrderByDescending(x => x.Cantidad).ThenBy(x => x.Producto).Take(5).ToList();

                if (ranking.Count == 0)
                {
                    panelRanking.Controls.Add(new Label
                    {
                        Dock = DockStyle.Fill,
                        Text = "Todavía no hay productos vendidos.",
                        Font = new Font("Segoe UI", 12F),
                        ForeColor = Color.Gray,
                        TextAlign = ContentAlignment.MiddleCenter
                    });
                }
                else
                {
                    var filas = new TableLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        ColumnCount = 2,
                        RowCount = 5,
                        Margin = Padding.Empty,
                        Padding = Padding.Empty
                    };
                    filas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73F));
                    filas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
                    for (int i = 0; i < 5; i++) filas.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
                    for (int i = 0; i < ranking.Count; i++)
                    {
                        var producto = ranking[i];
                        filas.Controls.Add(new Label
                        {
                            Dock = DockStyle.Fill,
                            AutoEllipsis = true,
                            Text = $"{i + 1}. {producto.Producto}",
                            Font = new Font("Segoe UI", 10F),
                            ForeColor = Color.FromArgb(50, 50, 50),
                            TextAlign = ContentAlignment.MiddleLeft
                        }, 0, i);
                        filas.Controls.Add(new Label
                        {
                            Dock = DockStyle.Fill,
                            Text = $"{producto.Cantidad} uds.",
                            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                            ForeColor = Bordo,
                            TextAlign = ContentAlignment.MiddleRight
                        }, 1, i);
                    }
                    panelRanking.Controls.Add(filas);
                }
            }
            catch (Exception ex)
            {
                panelRanking.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    Text = $"No se pudo cargar el ranking:\n{ex.Message}",
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                });
            }
            return bloque;
        }

        private static void AgregarTarjeta(TableLayoutPanel parent, string titulo, string valor, int columna)
        {
            var tarjeta = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, columna == 2 ? 0 : 12, 0) };
            tarjeta.Controls.Add(new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Bordo,
                Location = new Point(16, 15),
                Size = new Size(215, 27),
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });
            tarjeta.Controls.Add(new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 13F),
                ForeColor = Color.FromArgb(83, 80, 79),
                Location = new Point(16, 51),
                Size = new Size(215, 40),
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });
            parent.Controls.Add(tarjeta, columna, 0);
        }
    }
}
