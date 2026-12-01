namespace Galaveryfruits
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            menuStrip1 = new MenuStrip();
            tsmIngresar = new ToolStripMenuItem();
            tsmIniciarSesion = new ToolStripMenuItem();
            tsmRegistrarse = new ToolStripMenuItem();
            tsmSalir = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsmIngresar, tsmSalir });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(914, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // tsmIngresar
            // 
            tsmIngresar.DropDownItems.AddRange(new ToolStripItem[] { tsmIniciarSesion, tsmRegistrarse });
            tsmIngresar.Name = "tsmIngresar";
            tsmIngresar.Size = new Size(76, 24);
            tsmIngresar.Text = "Ingresar";
            // 
            // tsmIniciarSesion
            // 
            tsmIniciarSesion.Name = "tsmIniciarSesion";
            tsmIniciarSesion.Size = new Size(179, 26);
            tsmIniciarSesion.Text = "Iniciar Sesion";
            tsmIniciarSesion.Click += tsmIniciarSesion_Click;
            // 
            // tsmRegistrarse
            // 
            tsmRegistrarse.Name = "tsmRegistrarse";
            tsmRegistrarse.Size = new Size(179, 26);
            tsmRegistrarse.Text = "Registrarse";
            tsmRegistrarse.Click += tsmIniciarSesion_Click;
            // 
            // tsmSalir
            // 
            tsmSalir.Name = "tsmSalir";
            tsmSalir.Size = new Size(52, 24);
            tsmSalir.Text = "Salir";
            tsmSalir.Click += tsmSalir_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(914, 600);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Login";
            Text = "Login";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsmIngresar;
        private ToolStripMenuItem tsmIniciarSesion;
        private ToolStripMenuItem tsmRegistrarse;
        private ToolStripMenuItem tsmSalir;
    }
}