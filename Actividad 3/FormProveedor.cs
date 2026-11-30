using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public class FormProveedor : Form
    {
        private readonly TextBox txtNif = new TextBox();
        private readonly TextBox txtNombre = new TextBox();
        private readonly TextBox txtDireccion = new TextBox();
        private readonly DataGridView dgv = new DataGridView();

        public FormProveedor()
        {
            UI.Estilo(this, "Registro de proveedores", 900, 510);

            var gb = new GroupBox();
            gb.Text = "Datos del proveedor";
            gb.Location = new Point(15, 15);
            gb.Size = new Size(490, 150);
            UI.Campo(gb, "NIF:", txtNif, 0);
            UI.Campo(gb, "Nombre:", txtNombre, 1);
            UI.Campo(gb, "Dirección:", txtDireccion, 2);

            var btnAgregar = UI.Boton("AGREGAR", 525, 15, 360, UI.Azul);
            var btnModificar = UI.Boton("MODIFICAR", 525, 65, 175, UI.Verde);
            var btnEliminar = UI.Boton("ELIMINAR", 710, 65, 175, UI.Rojo);
            var btnMostrar = UI.Boton("MOSTRAR", 525, 115, 360, UI.Azul);
            var btnRegresar = UI.Boton("REGRESAR", 600, 165, 210, UI.Gris);

            btnAgregar.Click += BtnAgregar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnMostrar.Click += (s, e) =>
            {
                Mostrar();
                MessageBox.Show("Se encontraron " + dgv.Rows.Count + " registros");
            };
            btnRegresar.Click += (s, e) => Close();

            UI.ConfigurarGrid(dgv, 15, 225, 870, 270);
            dgv.CellClick += Dgv_CellClick;

            Controls.Add(gb);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnMostrar);
            Controls.Add(btnRegresar);
            Controls.Add(dgv);
        }

        private SqlParameter[] Parametros()
        {
            return new[]
            {
                new SqlParameter("@nif", txtNif.Text.Trim()),
                new SqlParameter("@nom", txtNombre.Text.Trim()),
                new SqlParameter("@dir", txtDireccion.Text.Trim())
            };
        }

        private bool DatosValidos()
        {
            if (txtNif.Text.Trim() == "" || txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("NIF y nombre son obligatorios.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Limpiar()
        {
            txtNif.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
            txtNif.Focus();
        }

        private void Mostrar()
        {
            try
            {
                dgv.DataSource = Db.Consultar(
                    "SELECT nif AS NIF, nombre AS Nombre, direccion AS Dirección " +
                    "FROM Proveedor ORDER BY idProveedor");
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
                Db.Ejecutar("INSERT INTO Proveedor (nif, nombre, direccion) VALUES (@nif, @nom, @dir)",
                            Parametros());
                MessageBox.Show("El proveedor fue agregado exitosamente");
                Mostrar();
                Limpiar();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Ya existe un proveedor con ese NIF.", "Aviso",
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
                    "UPDATE Proveedor SET nombre=@nom, direccion=@dir WHERE nif=@nif", Parametros());

                if (filas == 0)
                    MessageBox.Show("No existe un proveedor con ese NIF.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("El proveedor fue modificado exitosamente");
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
            if (txtNif.Text.Trim() == "")
            {
                MessageBox.Show("Escribe o selecciona el NIF del proveedor a eliminar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show("¿Seguro que deseas eliminar este proveedor?", "Confirmar",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                int filas = Db.Ejecutar("DELETE FROM Proveedor WHERE nif=@nif",
                                        new SqlParameter("@nif", txtNif.Text.Trim()));

                if (filas == 0)
                    MessageBox.Show("No existe un proveedor con ese NIF.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("El proveedor fue eliminado exitosamente");
                    Mostrar();
                    Limpiar();
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar: el proveedor tiene productos registrados.", "Aviso",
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
            txtNif.Text = Convert.ToString(f.Cells[0].Value);
            txtNombre.Text = Convert.ToString(f.Cells[1].Value);
            txtDireccion.Text = Convert.ToString(f.Cells[2].Value);
        }
    }
}