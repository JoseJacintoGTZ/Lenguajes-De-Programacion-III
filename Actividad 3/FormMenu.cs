using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();

            Text = "Menú principal";
            ClientSize = new Size(700, 400);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(230, 240, 250);
            Icon = Recursos.IconoUMI;

            var titulo = new Label();
            titulo.Text = "Bienvenido al sistema";
            titulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(30, 60, 110);
            titulo.AutoSize = false;
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Location = new Point(0, 40);
            titulo.Size = new Size(700, 50);
            Controls.Add(titulo);

            var subtitulo = new Label();
            subtitulo.Text = "Sistema de compraventa de calzado";
            subtitulo.Font = new Font("Segoe UI", 12);
            subtitulo.ForeColor = Color.FromArgb(30, 60, 110);
            subtitulo.AutoSize = false;
            subtitulo.TextAlign = ContentAlignment.MiddleCenter;
            subtitulo.Location = new Point(0, 95);
            subtitulo.Size = new Size(700, 30);
            Controls.Add(subtitulo);

            Controls.Add(NuevoBoton("Bienvenida", 140, 160, (s, e) => MenuBienvenida()));
            Controls.Add(NuevoBoton("Productos", 360, 160, (s, e) => MenuProductos()));
            Controls.Add(NuevoBoton("Registro", 140, 230, (s, e) => MenuRegistro()));
            Controls.Add(NuevoBoton("Compras", 360, 230, (s, e) => Abrir(new FormCompra())));
            Controls.Add(NuevoBoton("Salir", 250, 300, (s, e) => Application.Exit()));
        }

        private BotonRedondo NuevoBoton(string texto, int x, int y, EventHandler accion)
        {
            var b = new BotonRedondo();
            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(200, 50);
            b.Radio = 16;
            b.Click += accion;
            return b;
        }

        private void MenuBienvenida()
        {
            Abrir(new FormSubmenu("Bienvenida",
                new Opcion("Mensaje de bienvenida", () =>
                    MessageBox.Show("¡Bienvenido a nuestra zapatería! Aquí encontrarás calzado para toda la familia.",
                                    "Bienvenida")),
                new Opcion("¿Quiénes somos?", () =>
                    MessageBox.Show("Somos una zapatería dedicada a la venta de calzado para damas y caballeros, " +
                                    "con atención cercana y productos de calidad.",
                                    "¿Quiénes somos?")),
                new Opcion("Misión", () =>
                    MessageBox.Show("Ofrecer calzado cómodo, duradero y a buen precio, brindando a cada cliente " +
                                    "un servicio honesto y de calidad.",
                                    "Misión")),
                new Opcion("Visión", () =>
                    MessageBox.Show("Ser la zapatería de referencia de la región, reconocida por su variedad, " +
                                    "su servicio y la confianza de sus clientes.",
                                    "Visión"))));
        }

        private void MenuProductos()
        {
            Abrir(new FormSubmenu("Productos",
                new Opcion("Damas", () => new FormDamas().ShowDialog()),
                new Opcion("Caballeros", () => new FormCaballeros().ShowDialog())));
        }

        private void MenuRegistro()
        {
            Abrir(new FormSubmenu("Registro",
                new Opcion("Cliente", () => AbrirProtegido(new FormCliente())),
                new Opcion("Proveedor", () => AbrirProtegido(new FormProveedor())),
                new Opcion("Producto", () => AbrirProtegido(new FormProducto()))));
        }

        private void Abrir(Form formulario)
        {
            Hide();
            formulario.ShowDialog();
            Show();
        }

        private void AbrirProtegido(Form formulario)
        {
            if (FormAcceso.Solicitar())
                formulario.ShowDialog();
        }
    }
}