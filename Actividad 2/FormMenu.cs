using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();

            this.Text = "Menú";
            this.ClientSize = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 240, 250);

            Label titulo = new Label();
            titulo.Text = "Bienvenido al sistema";
            titulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(30, 60, 110);
            titulo.AutoSize = false;
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Location = new Point(0, 15);
            titulo.Size = new Size(700, 50);
            this.Controls.Add(titulo);

            PictureBox pic = new PictureBox();
            pic.Size = new Size(360, 230);
            pic.Location = new Point((700 - 360) / 2, 55);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Image = Properties.Resources.imagen;
            this.Controls.Add(pic);

            this.Controls.Add(NuevoBoton("Saludo", 140, 300, (s, e) => Abrir(new FormSaludo())));
            this.Controls.Add(NuevoBoton("Datos Personales", 360, 300, (s, e) => Abrir(new FormDatosPersonales())));
            this.Controls.Add(NuevoBoton("Operaciones Básicas", 140, 365, (s, e) => Abrir(new FormOperacionesBasicas())));
            this.Controls.Add(NuevoBoton("Salir", 360, 365, (s, e) => this.Close()));
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
        }

        private BotonRedondo NuevoBoton(string texto, int x, int y, EventHandler accion)
        {
            BotonRedondo b = new BotonRedondo();
            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(200, 50);
            b.Radio = 16;
            b.Click += accion;
            return b;
        }

        private void Abrir(Form formulario)
        {
            this.Hide();
            formulario.ShowDialog();
            this.Show();
        }
    }
}