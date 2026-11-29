using System;
using System.Windows.Forms;

namespace Actividad_2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FormIngreso ingreso = new FormIngreso();
            if (ingreso.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FormMenu());
            }
        }
    }
}