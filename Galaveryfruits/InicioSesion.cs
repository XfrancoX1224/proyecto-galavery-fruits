
using System;
using System.IO;
using System.Windows.Forms;

namespace Galaveryfruits
{
    public partial class InicioSesion : Form
    {
        string archivo = Application.StartupPath + @"\Usuarios.txt";

        public InicioSesion()
        {
            InitializeComponent();
            btnIniciar.Click += btnIniciar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (nombre == "" || contrasena == "")
            {
                MessageBox.Show("Ingrese su nombre y contraseña.");
            }
            else if (nombre.Contains(";") || contrasena.Contains(";"))
            {
                MessageBox.Show("No utilice el símbolo ; en sus datos.");
            }
            else
            {
                bool existe = false;

                if (File.Exists(archivo))
                {
                    string[] usuarios = File.ReadAllLines(archivo);

                    foreach (string linea in usuarios)
                    {
                        string[] datos = linea.Split(';');

                        if (datos.Length == 2)
                        {
                            if (datos[0].Equals(nombre, StringComparison.OrdinalIgnoreCase))
                            {
                                existe = true;
                                break;
                            }
                        }
                    }
                }

                if (existe == false)
                {
                    File.AppendAllText(archivo, nombre + ";" + contrasena + Environment.NewLine);
                    MessageBox.Show("Usuario registrado correctamente.");
                    txtNombre.Clear();
                    txtContrasena.Clear();
                }
                else
                {
                    MessageBox.Show("Este usuario ya está registrado.");
                }
            }
        }

        private void btnIniciar_Click(object? sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (nombre == "" || contrasena == "")
            {
                MessageBox.Show("Ingrese su nombre y contraseña.");
            }
            else
            {
                bool encontrado = false;

                if (File.Exists(archivo))
                {
                    string[] usuarios = File.ReadAllLines(archivo);

                    foreach (string linea in usuarios)
                    {
                        string[] datos = linea.Split(';');

                        if (datos.Length == 2)
                        {
                            if (datos[0].Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
                                datos[1] == contrasena)
                            {
                                encontrado = true;
                                break;
                            }
                        }
                    }
                }

                if (encontrado)
                {
                    MessageBox.Show("Bienvenido a Galavery Fruits.");

                    this.Hide();

                    Form1 ventana = new Form1();
                    ventana.ShowDialog();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                }
            }
        }
    }
}
