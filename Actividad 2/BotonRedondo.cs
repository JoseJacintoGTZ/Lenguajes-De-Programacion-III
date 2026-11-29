using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Actividad_2
{
    public class BotonRedondo : Button
    {
        private bool encima = false;

        public int Radio { get; set; } = 12;

        public BotonRedondo()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.FromArgb(30, 60, 110);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            encima = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            encima = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.Clear(this.Parent != null ? this.Parent.BackColor : SystemColors.Control);

            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            Color relleno = encima ? Color.FromArgb(55, 95, 160) : this.BackColor;

            using (GraphicsPath path = Redondeado(r, Radio))
            using (SolidBrush pincel = new SolidBrush(relleno))
            {
                g.FillPath(pincel, path);
            }

            TextRenderer.DrawText(g, this.Text, this.Font, r, this.ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.WordBreak);
        }

        private GraphicsPath Redondeado(Rectangle r, int radio)
        {
            int d = radio * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}