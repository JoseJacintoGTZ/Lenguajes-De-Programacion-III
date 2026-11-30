using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public static class UI
    {
        public static void Estilo(Form f, string titulo, int ancho, int alto)
        {
            f.Text = titulo;
            f.ClientSize = new Size(ancho, alto);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.BackColor = Color.FromArgb(230, 240, 250);
            f.ForeColor = Color.FromArgb(30, 60, 110);
            f.Icon = Recursos.IconoUMI;
        }

        public static BotonRedondo Boton(string texto, int x, int y, int ancho, Color color)
        {
            var b = new BotonRedondo();
            b.Text = texto;
            b.BackColor = color;
            b.Location = new Point(x, y);
            b.Size = new Size(ancho, 45);
            return b;
        }

        public static void Campo(GroupBox gb, string texto, Control caja, int fila)
        {
            var lbl = new Label();
            lbl.Text = texto;
            lbl.AutoSize = true;
            lbl.Location = new Point(20, 30 + fila * 36 + 4);
            caja.Location = new Point(180, 30 + fila * 36);
            caja.Width = 290;
            gb.Controls.Add(lbl);
            gb.Controls.Add(caja);
        }

        public static void ConfigurarGrid(DataGridView dgv, int x, int y, int ancho, int alto)
        {
            dgv.Location = new Point(x, y);
            dgv.Size = new Size(ancho, alto);
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
        }

        public static readonly Color Azul = Color.FromArgb(30, 60, 110);
        public static readonly Color Verde = Color.FromArgb(40, 150, 60);
        public static readonly Color Rojo = Color.FromArgb(190, 60, 50);
        public static readonly Color Gris = Color.FromArgb(120, 120, 120);
    }
}