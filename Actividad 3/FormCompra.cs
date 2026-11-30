using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public class FormCompra : Form
    {
        private readonly TextBox txtFolio = new TextBox();
        private readonly ComboBox cmbCliente = new ComboBox();
        private readonly ComboBox cmbProducto = new ComboBox();
        private readonly DateTimePicker dtpFecha = new DateTimePicker();
        private readonly DataGridView dgv = new DataGridView();

        public FormCompra()
        {
            UI.Estilo(this, "Registro de compras", 900, 540);

            var gb = new GroupBox();
            gb.Text = "Datos de la compra";
            gb.Location = new Point(15, 15);
            gb.Size = new Size(490, 200);

            txtFolio.ReadOnly = true;
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "yyyy-MM-dd";

            UI.Campo(gb, "Folio:", txtFolio, 0);
            UI.Campo(gb, "Cliente:", cmbCliente, 1);
            UI.Campo(gb, "Producto:", cmbProducto, 2);
            UI.Campo(gb, "Fecha:", dtpFecha, 3);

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
                CargarListas();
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
                CargarListas();
            };
        }

        private void CargarListas()
        {
            try
            {
                cmbCliente.DisplayMember = "texto";
                cmbCliente.ValueMember = "idCliente";
                cmbCliente.DataSource = Db.Consultar(
                    "SELECT idCliente, dni + ' - ' + nombre + ' ' + apellidos AS texto " +
                    "FROM Cliente ORDER BY nombre");

                cmbProducto.DisplayMember = "texto";
                cmbProducto.ValueMember = "idProducto";
                cmbProducto.DataSource = Db.Consultar(
                    "SELECT idProducto, codigo + ' - ' + nombre AS texto " +
                    "FROM Producto ORDER BY nombre");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las listas: " + ex.Message);
            }
        }

        private bool DatosValidos()
        {
            if (cmbCliente.SelectedValue == null || cmbProducto.SelectedValue == null)
            {
                MessageBox.Show("Debes tener clientes y productos registrados, y seleccionar uno de cada uno.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private SqlParameter[] Parametros()
        {
            return new[]
            {
                new SqlParameter("@cli", cmbCliente.SelectedValue),
                new SqlParameter("@pro", cmbProducto.SelectedValue),
                new SqlParameter("@fec", dtpFecha.Value.Date)
            };
        }

        private void Limpiar()
        {
            txtFolio.Clear();
            dtpFecha.Value = DateTime.Today;
        }

        private void Mostrar()
        {
            try
            {
                dgv.DataSource = Db.Consultar(
                    "SELECT c.idCompra AS Folio, cl.dni AS DNI, " +
                    "cl.nombre + ' ' + cl.apellidos AS Cliente, " +
                    "p.codigo AS Código, p.nombre AS Producto, p.precio AS Precio, " +
                    "c.fecha AS Fecha, c.idCliente, c.idProducto " +
                    "FROM Compra c " +
                    "JOIN Cliente cl ON cl.idCliente = c.idCliente " +
                    "JOIN Producto p ON p.idProducto = c.idProducto " +
                    "ORDER BY c.idCompra");
                dgv.Columns["idCliente"].Visible = false;
                dgv.Columns["idProducto"].Visible = false;
                dgv.Columns["Precio"].DefaultCellStyle.Format = "C2";
                dgv.Columns["Fecha"].DefaultCellStyle.Format = "yyyy-MM-dd";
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
                    "INSERT INTO Compra (idCliente, idProducto, fecha) VALUES (@cli, @pro, @fec)",
                    Parametros());
                MessageBox.Show("La compra fue agregada exitosamente");
                Mostrar();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo agregar: " + ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (txtFolio.Text == "")
            {
                MessageBox.Show("Selecciona en la tabla la compra que deseas modificar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!DatosValidos()) return;
            try
            {
                Db.Ejecutar(
                    "UPDATE Compra SET idCliente=@cli, idProducto=@pro, fecha=@fec WHERE idCompra=@id",
                    new SqlParameter("@cli", cmbCliente.SelectedValue),
                    new SqlParameter("@pro", cmbProducto.SelectedValue),
                    new SqlParameter("@fec", dtpFecha.Value.Date),
                    new SqlParameter("@id", Convert.ToInt32(txtFolio.Text)));

                MessageBox.Show("La compra fue modificada exitosamente");
                Mostrar();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo modificar: " + ex.Message);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (txtFolio.Text == "")
            {
                MessageBox.Show("Selecciona en la tabla la compra que deseas eliminar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show("¿Seguro que deseas eliminar esta compra?", "Confirmar",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                Db.Ejecutar("DELETE FROM Compra WHERE idCompra=@id",
                            new SqlParameter("@id", Convert.ToInt32(txtFolio.Text)));

                MessageBox.Show("La compra fue eliminada exitosamente");
                Mostrar();
                Limpiar();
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
            txtFolio.Text = Convert.ToString(f.Cells["Folio"].Value);
            cmbCliente.SelectedValue = f.Cells["idCliente"].Value;
            cmbProducto.SelectedValue = f.Cells["idProducto"].Value;
            dtpFecha.Value = Convert.ToDateTime(f.Cells["Fecha"].Value);
        }
    }
}