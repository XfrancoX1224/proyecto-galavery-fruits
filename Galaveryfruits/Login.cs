
using System;
using System.Windows.Forms;
namespace Galaveryfruits
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            tsmIniciarSesion.Click += tsmIniciarSesion_Click;
            tsmRegistrarse.Click += tsmRegistrarse_Click;
            tsmSalir.Click += tsmSalir_Click;
        }
        private void tsmIniciarSesion_Click(object? sender, EventArgs e)
        {
            this.Hide();
            InicioSesion ventana = new InicioSesion();
            ventana.ShowDialog();
            this.Show();
        }
        private void tsmRegistrarse_Click(object? sender, EventArgs e)
        {
            this.Hide();
            InicioSesion ventana = new InicioSesion();
            ventana.ShowDialog();
            this.Show();
        }
        private void tsmSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
