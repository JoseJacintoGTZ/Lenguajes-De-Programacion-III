using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class FormSaludo : Form
    {
        private TextBox txtNombre;

        public FormSaludo()
        {
            InitializeComponent();

            this.Text = "Saludo";
            this.ClientSize = new Size(420, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 240, 250);
            this.ForeColor = Color.FromArgb(30, 60, 110);

            PictureBox logo = new PictureBox();
            logo.Location = new Point(110, 10);
            logo.Size = new Size(200, 80);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Image = Properties.Resources.logoescuela;

            Label lbl = new Label();
            lbl.Text = "Ingresa tu nombre:";
            lbl.Font = new Font("Segoe UI", 11);
            lbl.Location = new Point(20, 118);
            lbl.AutoSize = true;

            txtNombre = new TextBox();
            txtNombre.Location = new Point(190, 116);
            txtNombre.Width = 200;

            BotonRedondo btnSaludar = new BotonRedondo();
            btnSaludar.Text = "Saludar";
            btnSaludar.Location = new Point(60, 185);
            btnSaludar.Size = new Size(120, 42);
            btnSaludar.Click += (s, e) =>
            {
                MessageBox.Show("Hola " + txtNombre.Text + ", ¿Qué tal va tu día?", "Saludo");
            };

            BotonRedondo btnRegresar = new BotonRedondo();
            btnRegresar.Text = "Regresar";
            btnRegresar.Location = new Point(240, 185);
            btnRegresar.Size = new Size(120, 42);
            btnRegresar.Click += (s, e) => this.Close();

            this.Controls.Add(logo);
            this.Controls.Add(lbl);
            this.Controls.Add(txtNombre);
            this.Controls.Add(btnSaludar);
            this.Controls.Add(btnRegresar);
        }

        private void FormSaludo_Load(object sender, EventArgs e)
        {
        }
    }
}