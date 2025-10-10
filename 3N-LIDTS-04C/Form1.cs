using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            txtNombre.TextChanged += validarNombre;
            txtApellidos.TextChanged += validarApellido;
            txtEdad.TextChanged += validarEdad;
            txtEstatura.TextChanged += validarEstatura;
            txtTelefono.Leave += validarTelefono;
        }
        private void insertarregistro(string nombre, string apellidos, string telefono, decimal estatura, int edad, string genero)
        {
            using (MySqlConnection conexion = new MySqlConnection(ConexionSQL))
            {
                conexion.Open();
                string insertquery = "INSERT INTO registros (nombre, apellidos, telefono, estatura, edad, genero) VALUES (@nombre, @apellidos, @telefono, @estatura, @edad, @genero)";
                using (MySqlCommand comando = new MySqlCommand(insertquery, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@apellidos", apellidos);
                    comando.Parameters.AddWithValue("@edad", edad);
                    comando.Parameters.AddWithValue("@genero", genero);
                    comando.Parameters.AddWithValue("@estatura", estatura);
                    comando.Parameters.AddWithValue("@telefono", telefono);
                    comando.ExecuteNonQuery();
                }
                conexion.Close();
            }

        }

        private bool esenterovalido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private bool edadvalida(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private bool telefonovalida(string valor)
        {
            return Regex.IsMatch(valor, @"^[0-9]+$");
        }

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esenterovalido(textBox.Text))
            {
                MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                textBox.Clear();

            }
        }
        private void validarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!esenterovalido(textBox.Text))
            {
                MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                textBox.Clear();
            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!edadvalida(textBox.Text))
            {
                MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                textBox.Clear();
            }
        }
        private void validarEstatura(object sender, EventArgs e)
        {

        }
        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!telefonovalida(textBox.Text))
            {
                MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                textBox.Clear();
            }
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
            else
            {
                genero = "no seleccionado";
            }
            insertarregistro(nombre, apellidos, tel, Convert.ToDecimal(estatura), Convert.ToInt32(edad), genero);
            string datos = $"nombre:{nombre}\n Apellidos:{apellidos}\r\n telefono:{tel}\r\n estatura:{estatura}\r\n edad:{edad}\r\n" +
                $"genero: {genero}\r\n";
            //MessageBox.Show(datos, "valores guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MessageBox.Show("Registro insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
