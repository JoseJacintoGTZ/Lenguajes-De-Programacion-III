using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public class FormCliente : Form
    {
        private readonly TextBox txtDni = new TextBox();
        private readonly TextBox txtNombre = new TextBox();
        private readonly TextBox txtApellidos = new TextBox();
        private readonly DateTimePicker dtpFecha = new DateTimePicker();
        private readonly TextBox txtTelefono = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly DataGridView dgv = new DataGridView();

        public FormCliente()
        {
            Text = "Registro de clientes";
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(230, 240, 250);
            ForeColor = Color.FromArgb(30, 60, 110);
            Icon = Recursos.IconoUMI;

            var gb = new GroupBox();
            gb.Text = "Datos personales";
            gb.Location = new Point(15, 15);
            gb.Size = new Size(490, 255);

            AgregarCampo(gb, "DNI:", txtDni, 0);
            AgregarCampo(gb, "Nombre(s):", txtNombre, 1);
            AgregarCampo(gb, "Apellido(s):", txtApellidos, 2);

            var lblFecha = new Label();
            lblFecha.Text = "Fecha de nacimiento:";
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 30 + 3 * 36 + 4);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "yyyy-MM-dd";
            dtpFecha.Location = new Point(180, 30 + 3 * 36);
            dtpFecha.Width = 290;
            gb.Controls.Add(lblFecha);
            gb.Controls.Add(dtpFecha);

            AgregarCampo(gb, "Teléfono:", txtTelefono, 4);
            AgregarCampo(gb, "Email:", txtEmail, 5);

            var btnAgregar = Boton("AGREGAR", 525, 20, 360, Color.FromArgb(30, 60, 110));
            var btnModificar = Boton("MODIFICAR", 525, 80, 175, Color.FromArgb(40, 150, 60));
            var btnEliminar = Boton("ELIMINAR", 710, 80, 175, Color.FromArgb(190, 60, 50));
            var btnMostrar = Boton("MOSTRAR", 525, 140, 360, Color.FromArgb(30, 60, 110));
            var btnRegresar = Boton("REGRESAR", 600, 200, 210, Color.FromArgb(120, 120, 120));

            btnAgregar.Click += BtnAgregar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnMostrar.Click += (s, e) =>
            {
                Mostrar();
                MessageBox.Show("Se encontraron " + dgv.Rows.Count + " registros");
            };
            btnRegresar.Click += (s, e) => Close();

            dgv.Location = new Point(15, 290);
            dgv.Size = new Size(870, 295);
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.CellClick += Dgv_CellClick;

            Controls.Add(gb);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnMostrar);
            Controls.Add(btnRegresar);
            Controls.Add(dgv);
        }

        private void AgregarCampo(GroupBox gb, string texto, TextBox caja, int fila)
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

        private BotonRedondo Boton(string texto, int x, int y, int ancho, Color color)
        {
            var b = new BotonRedondo();
            b.Text = texto;
            b.BackColor = color;
            b.Location = new Point(x, y);
            b.Size = new Size(ancho, 45);
            return b;
        }

        private SqlParameter[] Parametros()
        {
            return new[]
            {
                new SqlParameter("@dni", txtDni.Text.Trim()),
                new SqlParameter("@nom", txtNombre.Text.Trim()),
                new SqlParameter("@ape", txtApellidos.Text.Trim()),
                new SqlParameter("@fec", dtpFecha.Value.Date),
                new SqlParameter("@tel", txtTelefono.Text.Trim()),
                new SqlParameter("@mail", txtEmail.Text.Trim())
            };
        }

        private bool DatosValidos()
        {
            if (txtDni.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellidos.Text.Trim() == "")
            {
                MessageBox.Show("DNI, nombre y apellidos son obligatorios.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Limpiar()
        {
            txtDni.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            dtpFecha.Value = DateTime.Today;
            txtDni.Focus();
        }

        private void Mostrar()
        {
            try
            {
                dgv.DataSource = Db.Consultar(
                    "SELECT dni AS DNI, nombre AS Nombre, apellidos AS Apellidos, " +
                    "fechaNac AS [Fecha de nacimiento], telefono AS Teléfono, email AS Email " +
                    "FROM Cliente ORDER BY idCliente");
                dgv.Columns["Fecha de nacimiento"].DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar: " + ex.Message);
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!DatosValidos()) return;
            try
            {
                Db.Ejecutar(
                    "INSERT INTO Cliente (dni, nombre, apellidos, fechaNac, telefono, email) " +
                    "VALUES (@dni, @nom, @ape, @fec, @tel, @mail)", Parametros());

                MessageBox.Show("El usuario fue agregado exitosamente");
                Mostrar();
                Limpiar();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Ya existe un cliente con ese DNI.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo agregar: " + ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (!DatosValidos()) return;
            try
            {
                int filas = Db.Ejecutar(
                    "UPDATE Cliente SET nombre=@nom, apellidos=@ape, fechaNac=@fec, " +
                    "telefono=@tel, email=@mail WHERE dni=@dni", Parametros());

                if (filas == 0)
                    MessageBox.Show("No existe un cliente con ese DNI.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("El usuario fue modificado exitosamente");
                    Mostrar();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar: " + ex.Message);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (txtDni.Text.Trim() == "")
            {
                MessageBox.Show("Escribe o selecciona el DNI del cliente a eliminar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show("¿Seguro que deseas eliminar este cliente?", "Confirmar",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                int filas = Db.Ejecutar("DELETE FROM Cliente WHERE dni=@dni",
                                        new SqlParameter("@dni", txtDni.Text.Trim()));

                if (filas == 0)
                    MessageBox.Show("No existe un cliente con ese DNI.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("El usuario fue eliminado exitosamente");
                    Mostrar();
                    Limpiar();
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar: el cliente tiene compras registradas.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message);
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dgv.Rows[e.RowIndex];

            txtDni.Text = Convert.ToString(f.Cells[0].Value);
            txtNombre.Text = Convert.ToString(f.Cells[1].Value);
            txtApellidos.Text = Convert.ToString(f.Cells[2].Value);
            if (f.Cells[3].Value != null && f.Cells[3].Value != DBNull.Value)
                dtpFecha.Value = Convert.ToDateTime(f.Cells[3].Value);
            txtTelefono.Text = Convert.ToString(f.Cells[4].Value);
            txtEmail.Text = Convert.ToString(f.Cells[5].Value);
        }
    }
}