
using System;
using System.IO;
using System.Globalization;
using System.Windows.Forms;

namespace Galaveryfruits
{
    public partial class Form1 : Form
    {
        string ruta = Application.StartupPath + @"\Datos.txt";
        string[] frutas = Array.Empty<string>();
        string[] frutaSeleccionada = Array.Empty<string>();

        public Form1()
        {
            InitializeComponent();

            btnCargar.Click += btnCargar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnCatalogo.Click += btnCatalogo_Click;
            btnCargarTotal.Click += btnCargarTotal_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            dgvFrutas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvFrutas.AllowUserToAddRows = false;
            dgvFrutas.ReadOnly = true;
        }

        private void btnCargar_Click(object? sender, EventArgs e)
        {
            CargarFrutas();
        }

        private void CargarFrutas()
        {
            if (File.Exists(ruta))
            {
                frutas = File.ReadAllLines(ruta);
                dgvFrutas.Rows.Clear();

                foreach (string linea in frutas)
                {
                    string[] datos = linea.Split(';');

                    if (datos.Length == 4)
                    {
                        decimal precio;

                        if (decimal.TryParse(
                            datos[3],
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out precio))
                        {
                            dgvFrutas.Rows.Add(
                                datos[0],
                                datos[1],
                                datos[2],
                                "0",
                                precio.ToString("0.00"),
                                "0.00",
                                "0.00"
                            );
                        }
                    }
                }

                MessageBox.Show("Frutas cargadas correctamente.");
            }
            else
            {
                MessageBox.Show("No se encontró el archivo Datos.txt.");
            }
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            BuscarFruta();
        }

        private void BuscarFruta()
        {
            string codigo = txtCodigo.Text.Trim();

            if (codigo != "" && File.Exists(ruta))
            {
                frutas = File.ReadAllLines(ruta);
                bool encontrado = false;

                foreach (string linea in frutas)
                {
                    string[] datos = linea.Split(';');

                    if (datos.Length == 4)
                    {
                        if (datos[0].Trim().Equals(
                            codigo,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            MostrarFruta(datos);
                            encontrado = true;
                            break;
                        }
                    }
                }

                if (encontrado == false)
                {
                    LimpiarDatos();
                    MessageBox.Show("Fruta no encontrada.");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un código válido.");
            }
        }

        private void MostrarFruta(string[] datos)
        {
            decimal precio;

            if (decimal.TryParse(
                datos[3],
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out precio))
            {
                frutaSeleccionada = datos;

                lblCodigo.Text = datos[0];
                lblNombre.Text = datos[1];
                lblExportadora.Text = datos[2];
                lblPrecio.Text = "S/ " + precio.ToString("0.00");

                lblIgv.Text = "S/ 0.00";
                lblTotal.Text = "S/ 0.00";
            }
        }

        private void btnCargarTotal_Click(object? sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            decimal cantidad;
            decimal precio;

            if (frutaSeleccionada.Length == 4 &&
                decimal.TryParse(txtCantidad.Text, out cantidad) &&
                cantidad >= 10 &&
                decimal.TryParse(
                    frutaSeleccionada[3],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out precio))
            {
                decimal subtotal = precio * cantidad;
                decimal igv = subtotal * 0.18m;
                decimal total = subtotal + igv;

                lblIgv.Text = "S/ " + igv.ToString("0.00");
                lblTotal.Text = "S/ " + total.ToString("0.00");

                foreach (DataGridViewRow fila in dgvFrutas.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        string codigo = Convert.ToString(
                            fila.Cells[0].Value) ?? "";

                        if (codigo.Equals(
                            frutaSeleccionada[0],
                            StringComparison.OrdinalIgnoreCase))
                        {
                            fila.Cells[3].Value = cantidad.ToString("0.##");
                            fila.Cells[5].Value = igv.ToString("0.00");
                            fila.Cells[6].Value = total.ToString("0.00");
                        }
                    }
                }
            }
            else
            {
                lblIgv.Text = "S/ 0.00";
                lblTotal.Text = "S/ 0.00";

                MessageBox.Show(
                    "Seleccione una fruta e ingrese una cantidad mínima de 10 Kg.");
            }
        }

        private void btnCatalogo_Click(object? sender, EventArgs e)
        {
            Catalogo ventana = new Catalogo();
            ventana.ShowDialog();
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtCantidad.Clear();
            LimpiarDatos();
        }

        private void LimpiarDatos()
        {
            lblCodigo.Text = "";
            lblNombre.Text = "";
            lblExportadora.Text = "";
            lblPrecio.Text = "";
            lblIgv.Text = "S/ 0.00";
            lblTotal.Text = "S/ 0.00";

            frutaSeleccionada = Array.Empty<string>();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
