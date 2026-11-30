using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public class Opcion
    {
        public string Texto;
        public Action Accion;

        public Opcion(string texto, Action accion)
        {
            Texto = texto;
            Accion = accion;
        }
    }

    public class FormSubmenu : Form
    {
        public FormSubmenu(string titulo, params Opcion[] opciones)
        {
            int total = opciones.Length + 1;
            UI.Estilo(this, titulo, 420, 90 + total * 60 + 20);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lbl = new Label();
            lbl.Text = titulo;
            lbl.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Location = new Point(0, 20);
            lbl.Size = new Size(420, 45);
            Controls.Add(lbl);

            int y = 85;
            foreach (var op in opciones)
            {
                var accion = op.Accion;
                var b = UI.Boton(op.Texto, 80, y, 260, UI.Azul);
                b.Radio = 16;
                b.Height = 50;
                b.Click += (s, e) => accion();
                Controls.Add(b);
                y += 60;
            }

            var regresar = UI.Boton("Regresar", 80, y, 260, UI.Gris);
            regresar.Radio = 16;
            regresar.Height = 50;
            regresar.Click += (s, e) => Close();
            Controls.Add(regresar);
        }
    }
}