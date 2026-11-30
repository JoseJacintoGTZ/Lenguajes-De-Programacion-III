using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public class FormCatalogoBase : Form
    {
        private readonly CheckedListBox clbTallas = new CheckedListBox();
        private readonly DataGridView dgv = new DataGridView();

        public FormCatalogoBase(string categoria, string[,] productos)
        {
            Text = "Productos - " + categoria;
            ClientSize = new Size(700, 450);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(230, 240, 250);
            ForeColor = Color.FromArgb(30, 60, 110);
            Icon = Recursos.IconoUMI;

            var titulo = new Label();
            titulo.Text = "Catálogo de calzado para " + categoria.ToLower();
            titulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(20, 15);

            // Tallas del 21 al 27 con medias tallas
            var gbTallas = new GroupBox();
            gbTallas.Text = "Tallas disponibles";
            gbTallas.Location = new Point(20, 65);
            gbTallas.Size = new Size(160, 300);

            clbTallas.Location = new Point(15, 25);
            clbTallas.Size = new Size(130, 260);
            clbTallas.CheckOnClick = true;
            for (double t = 21; t <= 27; t += 0.5)
                clbTallas.Items.Add(t.ToString("0.#"));
            gbTallas.Controls.Add(clbTallas);

            // Catálogo
            dgv.Location = new Point(200, 65);
            dgv.Size = new Size(480, 300);
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.Columns.Add("producto", "Producto");
            dgv.Columns.Add("precio", "Precio");
            for (int i = 0; i < productos.GetLength(0); i++)
                dgv.Rows.Add(productos[i, 0], productos[i, 1]);

            var btnVer = new BotonRedondo();
            btnVer.Text = "Ver selección";
            btnVer.Location = new Point(200, 385);
            btnVer.Size = new Size(160, 42);
            btnVer.Click += BtnVer_Click;

            var btnRegresar = new BotonRedondo();
            btnRegresar.Text = "Regresar";
            btnRegresar.Location = new Point(520, 385);
            btnRegresar.Size = new Size(160, 42);
            btnRegresar.Click += (s, e) => Close();

            Controls.Add(titulo);
            Controls.Add(gbTallas);
            Controls.Add(dgv);
            Controls.Add(btnVer);
            Controls.Add(btnRegresar);
        }

        private void BtnVer_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null || clbTallas.CheckedItems.Count == 0)
            {
                MessageBox.Show("Selecciona un producto y al menos una talla.", "Aviso");
                return;
            }

            var tallas = new List<string>();
            foreach (var item in clbTallas.CheckedItems)
                tallas.Add(item.ToString());

            MessageBox.Show(
                "Producto: " + dgv.CurrentRow.Cells[0].Value + "\n" +
                "Precio: " + dgv.CurrentRow.Cells[1].Value + "\n" +
                "Tallas: " + string.Join(", ", tallas),
                "Selección");
        }
    }
}