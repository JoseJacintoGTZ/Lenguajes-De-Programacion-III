using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class FormDatosPersonales : Form
    {
        private Color fondo = Color.FromArgb(230, 240, 250);
        private Color azul = Color.FromArgb(30, 60, 110);

        public FormDatosPersonales()
        {
            InitializeComponent();

            this.Text = "Información personal";
            this.ClientSize = new Size(700, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = fondo;
            this.ForeColor = azul;

            TabControl tabs = new TabControl();
            tabs.Location = new Point(10, 10);
            tabs.Size = new Size(680, 440);

            TabPage tab1 = new TabPage("Datos Personales");
            TabPage tab2 = new TabPage("Datos clínicos");

            tab1.UseVisualStyleBackColor = false;
            tab1.BackColor = fondo;
            tab2.UseVisualStyleBackColor = false;
            tab2.BackColor = fondo;

            tabs.TabPages.Add(tab1);
            tabs.TabPages.Add(tab2);
            this.Controls.Add(tabs);

            ConstruirTab1(tab1);
            ConstruirTab2(tab2);
        }

        private void FormDatosPersonales_Load(object sender, EventArgs e)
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

        private BotonRedondo CrearRegresar(int x, int y)
        {
            BotonRedondo b = new BotonRedondo();
            b.Text = "Regresar";
            b.Location = new Point(x, y);
            b.Size = new Size(110, 40);
            b.Click += (s, e) => this.Close();
            return b;
        }

        private void ConstruirTab1(TabPage tab)
        {
            string[] etiquetas = { "Nombre", "Apellido", "Dirección", "Ciudad" };
            for (int i = 0; i < etiquetas.Length; i++)
            {
                Label l = new Label();
                l.Text = etiquetas[i];
                l.Location = new Point(20, 25 + i * 40);
                l.AutoSize = true;

                TextBox t = new TextBox();
                t.Location = new Point(150, 22 + i * 40);
                t.Width = 200;

                tab.Controls.Add(l);
                tab.Controls.Add(t);
            }

            Label lblFecha = new Label();
            lblFecha.Text = "Fecha de Nacimiento";
            lblFecha.Location = new Point(20, 185);
            lblFecha.AutoSize = true;

            DateTimePicker dtp = new DateTimePicker();
            dtp.Location = new Point(150, 182);
            dtp.Width = 200;
            dtp.Format = DateTimePickerFormat.Short;

            Label lblEstado = new Label();
            lblEstado.Text = "Estado civil";
            lblEstado.Location = new Point(20, 225);
            lblEstado.AutoSize = true;

            ComboBox cmbEstado = new ComboBox();
            cmbEstado.Location = new Point(150, 222);
            cmbEstado.Width = 200;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[] { "Soltero", "Casado", "Divorciado", "Viudo" });

            Label lblSexo = new Label();
            lblSexo.Text = "Sexo";
            lblSexo.Location = new Point(20, 265);
            lblSexo.AutoSize = true;

            Panel pSexo = new Panel();
            pSexo.Location = new Point(150, 258);
            pSexo.Size = new Size(200, 30);

            RadioButton rbHombre = new RadioButton();
            rbHombre.Text = "Hombre";
            rbHombre.Location = new Point(5, 4);
            rbHombre.AutoSize = true;

            RadioButton rbMujer = new RadioButton();
            rbMujer.Text = "Mujer";
            rbMujer.Location = new Point(100, 4);
            rbMujer.AutoSize = true;

            pSexo.Controls.Add(rbHombre);
            pSexo.Controls.Add(rbMujer);

            PictureBox pic = new PictureBox();
            pic.Location = new Point(365, 100);
            pic.Size = new Size(300, 130);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BorderStyle = BorderStyle.None;
            pic.Image = RecortarTransparente(Properties.Resources.imagen);

            tab.Controls.Add(lblFecha);
            tab.Controls.Add(dtp);
            tab.Controls.Add(lblEstado);
            tab.Controls.Add(cmbEstado);
            tab.Controls.Add(lblSexo);
            tab.Controls.Add(pSexo);
            tab.Controls.Add(pic);
            tab.Controls.Add(CrearRegresar(550, 335));
        }

        private void ConstruirTab2(TabPage tab)
        {
            string[] preguntas =
            {
                "¿Padeces de alguna enfermedad?",
                "¿Tienes alergias?",
                "¿Alguna vez te han operado?",
                "¿Haces ejercicio?",
                "¿Padeces de depresión?"
            };

            string[][] opciones =
            {
                new[] { "Diabetes", "Hipertensión", "Asma", "Gastritis", "Otra" },
                new[] { "Polen", "Polvo", "Penicilina", "Mariscos", "Otra" },
                new[] { "Apendicitis", "Amígdalas", "Cesárea", "Fractura", "Otra" },
                new[] { "Caminar", "Correr", "Gimnasio", "Natación", "Fútbol" },
                null
            };

            for (int i = 0; i < preguntas.Length; i++)
            {
                int y = 25 + i * 55;

                Label l = new Label();
                l.Text = preguntas[i];
                l.Location = new Point(20, y + 4);
                l.AutoSize = true;

                Panel p = new Panel();
                p.Location = new Point(260, y);
                p.Size = new Size(120, 28);

                RadioButton rbSi = new RadioButton();
                rbSi.Text = "Sí";
                rbSi.Location = new Point(5, 3);
                rbSi.AutoSize = true;

                RadioButton rbNo = new RadioButton();
                rbNo.Text = "No";
                rbNo.Location = new Point(60, 3);
                rbNo.AutoSize = true;

                p.Controls.Add(rbSi);
                p.Controls.Add(rbNo);

                tab.Controls.Add(l);
                tab.Controls.Add(p);

                if (opciones[i] != null)
                {
                    ComboBox c = new ComboBox();
                    c.Location = new Point(400, y + 2);
                    c.Width = 160;
                    c.DropDownStyle = ComboBoxStyle.DropDownList;
                    c.Items.AddRange(opciones[i]);
                    tab.Controls.Add(c);
                }
            }

            tab.Controls.Add(CrearRegresar(550, 335));
        }
    }
}