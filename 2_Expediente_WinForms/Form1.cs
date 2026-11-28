using System;
using System.Drawing;
using System.Windows.Forms;

namespace BienvenidaUMI
{
    public partial class Form1 : Form
    {
        private TextBox txtNombre;
        private TextBox txtFecha;
        private TextBox txtDireccion;
        private ListBox lstEstados;
        private RadioButton rbMatutino;
        private RadioButton rbVespertino;
        private Button btnGuardar;

        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            // Ventana
            this.Text = "Expediente de alumno";
            this.ClientSize = new Size(620, 440);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Caja de datos del Alumno
            GroupBox gbDatos = new GroupBox();
            gbDatos.Text = "Datos del alumno";
            gbDatos.Location = new Point(20, 20);
            gbDatos.Size = new Size(320, 140);

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre completo";
            lblNombre.Location = new Point(15, 32);
            lblNombre.AutoSize = true;

            Label lblFecha = new Label();
            lblFecha.Text = "Fecha de nacimiento";
            lblFecha.Location = new Point(15, 65);
            lblFecha.AutoSize = true;

            Label lblDireccion = new Label();
            lblDireccion.Text = "Dirección";
            lblDireccion.Location = new Point(15, 98);
            lblDireccion.AutoSize = true;

            txtNombre = new TextBox();
            txtNombre.Location = new Point(145, 29);
            txtNombre.Width = 155;

            txtFecha = new TextBox();
            txtFecha.Location = new Point(145, 62);
            txtFecha.Width = 155;

            txtDireccion = new TextBox();
            txtDireccion.Location = new Point(145, 95);
            txtDireccion.Width = 155;

            gbDatos.Controls.Add(lblNombre);
            gbDatos.Controls.Add(lblFecha);
            gbDatos.Controls.Add(lblDireccion);
            gbDatos.Controls.Add(txtNombre);
            gbDatos.Controls.Add(txtFecha);
            gbDatos.Controls.Add(txtDireccion);

            // Caja de Estados de Mexico
            lstEstados = new ListBox();
            lstEstados.Location = new Point(20, 175);
            lstEstados.Size = new Size(320, 230);
            lstEstados.Items.AddRange(new object[]
            {
                "Aguascalientes", "Baja California", "Baja California Sur", "Campeche",
                "Chiapas", "Chihuahua", "Ciudad de México", "Coahuila",
                "Colima", "Durango", "Estado de México", "Guanajuato",
                "Guerrero", "Hidalgo", "Jalisco", "Michoacán",
                "Morelos", "Nayarit", "Nuevo León", "Oaxaca",
                "Puebla", "Querétaro", "Quintana Roo", "San Luis Potosí",
                "Sinaloa", "Sonora", "Tabasco", "Tamaulipas",
                "Tlaxcala", "Veracruz", "Yucatán", "Zacatecas"
            });

            // Caja de horarios
            GroupBox gbHorarios = new GroupBox();
            gbHorarios.Text = "Horarios";
            gbHorarios.Location = new Point(365, 20);
            gbHorarios.Size = new Size(220, 110);

            rbMatutino = new RadioButton();
            rbMatutino.Text = "Matutino";
            rbMatutino.Location = new Point(20, 32);
            rbMatutino.AutoSize = true;

            rbVespertino = new RadioButton();
            rbVespertino.Text = "Vespertino";
            rbVespertino.Location = new Point(20, 65);
            rbVespertino.AutoSize = true;

            gbHorarios.Controls.Add(rbMatutino);
            gbHorarios.Controls.Add(rbVespertino);

            // Boton guardar
            btnGuardar = new Button();
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(495, 380);
            btnGuardar.Size = new Size(90, 32);
            btnGuardar.Click += BtnGuardar_Click;

            // Muestra controles en la ventana
            this.Controls.Add(gbDatos);
            this.Controls.Add(lstEstados);
            this.Controls.Add(gbHorarios);
            this.Controls.Add(btnGuardar);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string horario = rbMatutino.Checked ? "matutino" :
                             rbVespertino.Checked ? "vespertino" : "No especificado";
            string estado = lstEstados.SelectedItem != null
                ? lstEstados.SelectedItem.ToString()
                : "No especificado";

            MessageBox.Show(
                $"Nombre completo: {txtNombre.Text}\n" +
                $"Fecha de nacimiento: {txtFecha.Text}\n" +
                $"Dirección: {txtDireccion.Text}\n" +
                $"Estado: {estado}\n" +
                $"Horario: {horario}",
                "Expediente guardado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}