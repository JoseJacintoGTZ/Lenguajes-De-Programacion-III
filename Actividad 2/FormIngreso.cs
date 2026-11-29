using System;
using System.Drawing;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class FormIngreso : Form
    {
        private TextBox txtPass;

        public FormIngreso()
        {
            InitializeComponent();

            this.Text = "Ingreso";
            this.ClientSize = new Size(320, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(230, 240, 250);
            this.ForeColor = Color.FromArgb(30, 60, 110);

            PictureBox logo = new PictureBox();
            logo.Location = new Point(60, 10);
            logo.Size = new Size(200, 80);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Image = Properties.Resources.logoescuela;

            Label lbl = new Label();
            lbl.Text = "Ingresa la contraseña de acceso:";
            lbl.Font = new Font("Segoe UI", 11);
            lbl.Location = new Point(20, 105);
            lbl.AutoSize = true;

            txtPass = new TextBox();
            txtPass.Location = new Point(20, 140);
            txtPass.Width = 280;
            txtPass.UseSystemPasswordChar = true;

            BotonRedondo btnEntrar = new BotonRedondo();
            btnEntrar.Text = "Entrar";
            btnEntrar.Location = new Point(20, 190);
            btnEntrar.Size = new Size(120, 38);
            btnEntrar.Click += BtnEntrar_Click;

            BotonRedondo btnCancelar = new BotonRedondo();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(180, 190);
            btnCancelar.Size = new Size(120, 38);
            btnCancelar.DialogResult = DialogResult.Cancel;

            this.Controls.Add(logo);
            this.Controls.Add(lbl);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnEntrar);
            this.Controls.Add(btnCancelar);

            this.AcceptButton = btnEntrar;
            this.CancelButton = btnCancelar;
        }

        private void FormIngreso_Load(object sender, EventArgs e)
        {
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (txtPass.Text == "1234")
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}