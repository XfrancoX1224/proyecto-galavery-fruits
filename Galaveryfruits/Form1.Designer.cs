namespace Galaveryfruits
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgvFrutas = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colFruta = new DataGridViewTextBoxColumn();
            colExportadora = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colIgv = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            label1 = new Label();
            lblNombre = new Label();
            lblExportadora = new Label();
            label5 = new Label();
            lblPrecio = new Label();
            txtCodigo = new TextBox();
            txtCantidad = new TextBox();
            btnCargar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            pictureBox1 = new PictureBox();
            lblTotal = new Label();
            lblCodigo = new Label();
            lblIgv = new Label();
            btnBuscar = new Button();
            btnCatalogo = new Button();
            btnCargarTotal = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFrutas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvFrutas
            // 
            dgvFrutas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFrutas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFrutas.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colFruta, colExportadora, colCantidad, colPrecio, colIgv, colTotal });
            dgvFrutas.Location = new Point(366, 117);
            dgvFrutas.Margin = new Padding(3, 4, 3, 4);
            dgvFrutas.Name = "dgvFrutas";
            dgvFrutas.RowHeadersWidth = 51;
            dgvFrutas.Size = new Size(693, 253);
            dgvFrutas.TabIndex = 0;
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Código";
            colCodigo.MinimumWidth = 6;
            colCodigo.Name = "colCodigo";
            // 
            // colFruta
            // 
            colFruta.HeaderText = "Fruta";
            colFruta.MinimumWidth = 6;
            colFruta.Name = "colFruta";
            // 
            // colExportadora
            // 
            colExportadora.HeaderText = "Exportadora";
            colExportadora.MinimumWidth = 6;
            colExportadora.Name = "colExportadora";
            // 
            // colCantidad
            // 
            colCantidad.HeaderText = "Cantidad (Kg)";
            colCantidad.MinimumWidth = 6;
            colCantidad.Name = "colCantidad";
            // 
            // colPrecio
            // 
            colPrecio.HeaderText = "Precio/Kg (S/)";
            colPrecio.MinimumWidth = 6;
            colPrecio.Name = "colPrecio";
            // 
            // colIgv
            // 
            colIgv.HeaderText = "Igv";
            colIgv.MinimumWidth = 6;
            colIgv.Name = "colIgv";
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total (S/)";
            colTotal.MinimumWidth = 6;
            colTotal.Name = "colTotal";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(221, 12);
            label1.Name = "label1";
            label1.Size = new Size(523, 81);
            label1.TabIndex = 1;
            label1.Text = "   Galavery Fruits ";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            lblNombre.Location = new Point(27, 401);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(321, 32);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre De La Fruta:";
            // 
            // lblExportadora
            // 
            lblExportadora.AutoSize = true;
            lblExportadora.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            lblExportadora.Location = new Point(27, 465);
            lblExportadora.Name = "lblExportadora";
            lblExportadora.Size = new Size(341, 32);
            lblExportadora.TabIndex = 4;
            lblExportadora.Text = "Empresa Exportadora:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            label5.Location = new Point(421, 415);
            label5.Name = "label5";
            label5.Size = new Size(224, 32);
            label5.TabIndex = 5;
            label5.Text = "Cantidad (Kg):";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            lblPrecio.Location = new Point(27, 526);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(286, 32);
            lblPrecio.TabIndex = 6;
            lblPrecio.Text = "Precio Por KG (S/):";
            // 
            // txtCodigo
            // 
            txtCodigo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigo.Location = new Point(187, 247);
            txtCodigo.Margin = new Padding(3, 4, 3, 4);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(161, 34);
            txtCodigo.TabIndex = 8;
            // 
            // txtCantidad
            // 
            txtCantidad.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            txtCantidad.Location = new Point(675, 412);
            txtCantidad.Margin = new Padding(3, 4, 3, 4);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(132, 39);
            txtCantidad.TabIndex = 10;
            // 
            // btnCargar
            // 
            btnCargar.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnCargar.ForeColor = Color.DarkOliveGreen;
            btnCargar.Location = new Point(39, 154);
            btnCargar.Margin = new Padding(3, 4, 3, 4);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(300, 63);
            btnCargar.TabIndex = 13;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.ButtonHighlight;
            btnLimpiar.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.Black;
            btnLimpiar.Location = new Point(890, 429);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(159, 84);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnSalir.ForeColor = Color.Black;
            btnSalir.Location = new Point(890, 550);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(159, 84);
            btnSalir.TabIndex = 15;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(35, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Lucida Fax", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(515, 563);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(130, 46);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "Total";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            lblCodigo.Location = new Point(27, 338);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(250, 32);
            lblCodigo.TabIndex = 18;
            lblCodigo.Text = "Código de Fruta";
            // 
            // lblIgv
            // 
            lblIgv.AutoSize = true;
            lblIgv.Font = new Font("Lucida Fax", 16.2F, FontStyle.Bold);
            lblIgv.Location = new Point(27, 590);
            lblIgv.Name = "lblIgv";
            lblIgv.Size = new Size(158, 32);
            lblIgv.TabIndex = 19;
            lblIgv.Text = "Igv (18%):";
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.DarkOliveGreen;
            btnBuscar.Location = new Point(39, 234);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(133, 63);
            btnBuscar.TabIndex = 20;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnCatalogo
            // 
            btnCatalogo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnCatalogo.ForeColor = Color.DarkOliveGreen;
            btnCatalogo.Location = new Point(784, 30);
            btnCatalogo.Margin = new Padding(3, 4, 3, 4);
            btnCatalogo.Name = "btnCatalogo";
            btnCatalogo.Size = new Size(249, 63);
            btnCatalogo.TabIndex = 21;
            btnCatalogo.Text = "Catalogo";
            btnCatalogo.UseVisualStyleBackColor = true;
            btnCatalogo.Click += btnCatalogo_Click;
            // 
            // btnCargarTotal
            // 
            btnCargarTotal.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnCargarTotal.ForeColor = Color.DarkOliveGreen;
            btnCargarTotal.Location = new Point(474, 476);
            btnCargarTotal.Margin = new Padding(3, 4, 3, 4);
            btnCargarTotal.Name = "btnCargarTotal";
            btnCargarTotal.Size = new Size(249, 63);
            btnCargarTotal.TabIndex = 22;
            btnCargarTotal.Text = "Cargar Total";
            btnCargarTotal.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1071, 660);
            Controls.Add(btnCargarTotal);
            Controls.Add(btnCatalogo);
            Controls.Add(btnBuscar);
            Controls.Add(lblIgv);
            Controls.Add(lblCodigo);
            Controls.Add(lblTotal);
            Controls.Add(pictureBox1);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCargar);
            Controls.Add(txtCantidad);
            Controls.Add(txtCodigo);
            Controls.Add(lblPrecio);
            Controls.Add(label5);
            Controls.Add(lblExportadora);
            Controls.Add(lblNombre);
            Controls.Add(label1);
            Controls.Add(dgvFrutas);
            DoubleBuffered = true;
            ForeColor = Color.DarkOliveGreen;
            Name = "Form1";
            Text = "Form1";
            TransparencyKey = Color.Lime;
            ((System.ComponentModel.ISupportInitialize)dgvFrutas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFrutas;
        private Label label1;
        private Label lblNombre;
        private Label lblExportadora;
        private Label label5;
        private Label lblPrecio;
        private ComboBox comboBox1;
        private TextBox txtCodigo;
        private TextBox textBox2;
        private TextBox txtCantidad;
        private TextBox textBox4;
        private Button btnCargar;
        private Button btnLimpiar;
        private Button btnSalir;
        private PictureBox pictureBox1;
        private Label lblTotal;
        private Label lblCodigo;
        private Label lblIgv;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colFruta;
        private DataGridViewTextBoxColumn colExportadora;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colIgv;
        private DataGridViewTextBoxColumn colTotal;
        private Button btnBuscar;
        private Button btnCatalogo;
        private Button btnCargarTotal;
    }
}
