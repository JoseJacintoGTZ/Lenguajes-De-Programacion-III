using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class FormOperacionesBasicas : Form
    {
        private TextBox[] txtNum = new TextBox[6];
        private TextBox txtResultado;

        public FormOperacionesBasicas()
        {
            InitializeComponent();

            this.Text = "Operaciones Básicas";
            this.ClientSize = new Size(470, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(230, 240, 250);
            this.ForeColor = Color.FromArgb(30, 60, 110);

            Label explicacion = new Label();
            explicacion.Text = "Escribe 6 números y elige una operación.\n" +
                               "Suma y multiplicación usan los 6 números; resta y división\n" +
                               "se aplican en orden (número 1 con los demás).";
            explicacion.Location = new Point(20, 15);
            explicacion.AutoSize = true;

            for (int i = 0; i < 6; i++)
            {
                Label l = new Label();
                l.Text = "Número " + (i + 1);
                l.Location = new Point(20, 83 + i * 38);
                l.AutoSize = true;

                txtNum[i] = new TextBox();
                txtNum[i].Location = new Point(110, 80 + i * 38);
                txtNum[i].Width = 120;

                this.Controls.Add(l);
                this.Controls.Add(txtNum[i]);
            }

            Label lblRes = new Label();
            lblRes.Text = "Resultado";
            lblRes.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblRes.Location = new Point(20, 315);
            lblRes.AutoSize = true;

            txtResultado = new TextBox();
            txtResultado.Location = new Point(110, 312);
            txtResultado.Width = 120;
            txtResultado.ReadOnly = true;

            PictureBox logo = new PictureBox();
            logo.Location = new Point(85, 355);
            logo.Size = new Size(300, 75);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Image = RecortarTransparente(Properties.Resources.imagen);

            this.Controls.Add(explicacion);
            this.Controls.Add(lblRes);
            this.Controls.Add(txtResultado);
            this.Controls.Add(logo);

            this.Controls.Add(NuevoBoton("Suma", 80, (s, e) => Calcular('+')));
            this.Controls.Add(NuevoBoton("Resta", 125, (s, e) => Calcular('-')));
            this.Controls.Add(NuevoBoton("Multiplicación", 170, (s, e) => Calcular('*')));
            this.Controls.Add(NuevoBoton("División", 215, (s, e) => Calcular('/')));
            this.Controls.Add(NuevoBoton("Limpiar", 260, (s, e) => Limpiar()));
            this.Controls.Add(NuevoBoton("Regresar", 305, (s, e) => this.Close()));
        }

        private void FormOperacionesBasicas_Load(object sender, EventArgs e)
        {
        }

        private Bitmap RecortarTransparente(Bitmap origen)
        {
            int minX = origen.Width, minY = origen.Height, maxX = -1, maxY = -1;

            for (int y = 0; y < origen.Height; y++)
            {
                for (int x = 0; x < origen.Width; x++)
                {
                    if (origen.GetPixel(x, y).A > 10)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < 0) return origen;

            Rectangle area = Rectangle.FromLTRB(minX, minY, maxX + 1, maxY + 1);
            return origen.Clone(area, origen.PixelFormat);
        }

        private BotonRedondo NuevoBoton(string texto, int y, EventHandler accion)
        {
            BotonRedondo b = new BotonRedondo();
            b.Text = texto;
            b.Location = new Point(290, y);
            b.Size = new Size(150, 36);
            b.Click += accion;
            return b;
        }

        private bool LeerNumeros(out double[] n)
        {
            n = new double[6];
            for (int i = 0; i < 6; i++)
            {
                if (!double.TryParse(txtNum[i].Text, out n[i]))
                {
                    MessageBox.Show("Escribe un número válido en el campo " + (i + 1) + ".", "Aviso");
                    txtNum[i].Focus();
                    return false;
                }
            }
            return true;
        }

        private void Calcular(char operacion)
        {
            double[] n;
            if (!LeerNumeros(out n)) return;

            double r = n[0];
            for (int i = 1; i < 6; i++)
            {
                switch (operacion)
                {
                    case '+': r += n[i]; break;
                    case '-': r -= n[i]; break;
                    case '*': r *= n[i]; break;
                    case '/':
                        if (n[i] == 0)
                        {
                            MessageBox.Show("No se puede dividir entre cero.", "Aviso");
                            return;
                        }
                        r /= n[i];
                        break;
                }
            }
            txtResultado.Text = r.ToString();
        }

        private void Limpiar()
        {
            foreach (TextBox t in txtNum) t.Clear();
            txtResultado.Clear();
            txtNum[0].Focus();
        }
    }
}