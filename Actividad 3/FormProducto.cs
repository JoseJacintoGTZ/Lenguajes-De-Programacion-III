using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public class FormProducto : Form
    {
        private readonly TextBox txtCodigo = new TextBox();
        private readonly TextBox txtNombre = new TextBox();
        private readonly TextBox txtPrecio = new TextBox();
        private readonly ComboBox cmbProveedor = new ComboBox();
        private readonly DataGridView dgv = new DataGridView();

        public FormProducto()
        {
            UI.Estilo(this, "Registro de productos", 900, 540);

            var gb = new GroupBox();
            gb.Text = "Datos del producto";
            gb.Location = new Point(15, 15);
            gb.Size = new Size(490, 200);

            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            UI.Campo(gb, "Código:", txtCodigo, 0);
            UI.Campo(gb, "Nombre:", txtNombre, 1);
            UI.Campo(gb, "Precio:", txtPrecio, 2);
            UI.Campo(gb, "Proveedor:", cmbProveedor, 3);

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
                CargarProveedores();
                Mostrar();
                MessageBox.Show("Se encontraron " + dgv.Rows.Count + " registros");
            };
            btnRegresar.Click += (s, e) => Close();

            UI.ConfigurarGrid(dgv, 15, 230, 870, 290);
            dgv.CellClick += Dgv_CellClick;

            Controls.Add(gb);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnMostrar);
            Controls.Add(btnRegresar);
            Controls.Add(dgv);

            Load += (s, e) =>
            {
                CargarProveedores();
            };
        }

        private void CargarProveedores()
        {
            try
            {
                cmbProveedor.DisplayMember = "nombre";
                cmbProveedor.ValueMember = "idProveedor";
                cmbProveedor.DataSource = Db.Consultar(
                    "SELECT idProveedor, nombre FROM Proveedor ORDER BY nombre");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los proveedores: " + ex.Message);
            }
        }

        private bool LeerDatos(out decimal precio)
        {
            precio = 0;
            if (txtCodigo.Text.Trim() == "" || txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Código y nombre son obligatorios.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Escribe un precio válido mayor a cero.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Primero registra un proveedor y selecciónalo.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private SqlParameter[] Parametros(decimal precio)
        {
            return new[]
            {
                new SqlParameter("@cod", txtCodigo.Text.Trim()),
                new SqlParameter("@nom", txtNombre.Text.Trim()),
                new SqlParameter("@pre", precio),
                new SqlParameter("@prov", cmbProveedor.SelectedValue)
            };
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCodigo.Focus();
        }

        private void Mostrar()
        {
            try
            {
                dgv.DataSource = Db.Consultar(
                    "SELECT p.codigo AS Código, p.nombre AS Nombre, p.precio AS Precio, " +
                    "pr.nombre AS Proveedor, p.idProveedor " +
                    "FROM Producto p JOIN Proveedor pr ON pr.idProveedor = p.idProveedor " +
                    "ORDER BY p.idProducto");
                dgv.Columns["idProveedor"].Visible = false;
                dgv.Columns["Precio"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar: " + ex.Message);
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            decimal precio;
            if (!LeerDatos(out precio)) return;
            try
            {
                Db.Ejecutar(
                    "INSERT INTO Producto (codigo, nombre, precio, idProveedor) " +
                    "VALUES (@cod, @nom, @pre, @prov)", Parametros(precio));
                MessageBox.Show("El producto fue agregado exitosamente");
                Mostrar();
                Limpiar();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Ya existe un producto con ese código.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo agregar: " + ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            decimal precio;
            if (!LeerDatos(out precio)) return;
            try
            {
                int filas = Db.Ejecutar(
                    "UPDATE Producto SET nombre=@nom, precio=@pre, idProveedor=@prov " +
                    "WHERE codigo=@cod", Parametros(precio));

                if (filas == 0)
                    MessageBox.Show("No existe un producto con ese código.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("El producto fue modificado exitosamente");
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
            if (txtCodigo.Text.Trim() == "")
            {
                MessageBox.Show("Escribe o selecciona el código del producto a eliminar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show("¿Seguro que deseas eliminar este producto?", "Confirmar",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                int filas = Db.Ejecutar("DELETE FROM Producto WHERE codigo=@cod",
                                        new SqlParameter("@cod", txtCodigo.Text.Trim()));

                if (filas == 0)
                    MessageBox.Show("No existe un producto con ese código.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("El producto fue eliminado exitosamente");
                    Mostrar();
                    Limpiar();
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar: el producto tiene compras registradas.", "Aviso",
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
            txtCodigo.Text = Convert.ToString(f.Cells["Código"].Value);
            txtNombre.Text = Convert.ToString(f.Cells["Nombre"].Value);
            txtPrecio.Text = Convert.ToDecimal(f.Cells["Precio"].Value).ToString("0.00");
            cmbProveedor.SelectedValue = f.Cells["idProveedor"].Value;
        }
    }
}