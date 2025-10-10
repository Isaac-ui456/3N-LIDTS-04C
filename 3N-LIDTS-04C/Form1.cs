using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace _3N_LIDTS_04C
{
    public partial class Form1 : Form
    {
        string ConexionSQL = "Server=localhost;Port=3306;Database=programación;Uid=root;Pwd=1234;";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtEdad.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre=txtNombre.Text;
            string apellidos=txtApellidos.Text;
            string edad=txtEdad.Text;
            string estatura=txtEstatura.Text;
            string tel=txtTelefono.Text;
            string genero = "";
            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked) {
                genero = "Femenino";
            }
            string datos = $"Nombre:{nombre}\r\nApellidos:{apellidos}\r\nEdad:{edad}\r\nEstatura:{estatura}\r\nTelefono:{tel}\r\n";
            MessageBox.Show(datos, "Valores Registrados",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
