using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    // Ventana que pide la contraseña de acceso
    public class FormAcceso : Form
    {
        private const string Clave = "1234";   // contraseña de acceso (cámbiala si quieres)
        private readonly TextBox txtPass = new TextBox();

        public FormAcceso()
        {
            Text = "Acceso restringido";
            ClientSize = new Size(340, 200);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(230, 240, 250);
            ForeColor = Color.FromArgb(30, 60, 110);
            Icon = Recursos.IconoUMI;

            var lbl = new Label();
            lbl.Text = "Ingresa la contraseña de acceso:";
            lbl.Font = new Font("Segoe UI", 11);
            lbl.AutoSize = true;
            lbl.Location = new Point(20, 25);

            txtPass.Location = new Point(20, 65);
            txtPass.Width = 300;
            txtPass.UseSystemPasswordChar = true;

            var btnEntrar = new BotonRedondo();
            btnEntrar.Text = "Entrar";
            btnEntrar.Location = new Point(20, 120);
            btnEntrar.Size = new Size(130, 42);
            btnEntrar.Click += BtnEntrar_Click;

            var btnCancelar = new BotonRedondo();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(190, 120);
            btnCancelar.Size = new Size(130, 42);
            btnCancelar.DialogResult = DialogResult.Cancel;

            Controls.Add(lbl);
            Controls.Add(txtPass);
            Controls.Add(btnEntrar);
            Controls.Add(btnCancelar);

            AcceptButton = btnEntrar;
            CancelButton = btnCancelar;
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (txtPass.Text == Clave)
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta", "Acceso denegado",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Clear();
                txtPass.Focus();
            }
        }

        // Método de ayuda: devuelve true si la contraseña fue correcta
        public static bool Solicitar()
        {
            using (var f = new FormAcceso())
                return f.ShowDialog() == DialogResult.OK;
        }
    }
}