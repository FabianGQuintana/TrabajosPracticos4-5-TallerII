namespace TrabajoPractico5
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
            PBFoto = new PictureBox();
            panel1 = new Panel();
            txtSaldo = new TextBox();
            txtFoto = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            dtpFecha = new DateTimePicker();
            rbMujer = new RadioButton();
            rbHombre = new RadioButton();
            LSaldo = new Label();
            LSexo = new Label();
            LFechaN = new Label();
            LApellido = new Label();
            LNombre = new Label();
            BFoto = new Button();
            BAgregar = new Button();
            openFileDialog1 = new OpenFileDialog();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)PBFoto).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // PBFoto
            // 
            PBFoto.Image = Properties.Resources.boy;
            PBFoto.Location = new Point(716, 69);
            PBFoto.Name = "PBFoto";
            PBFoto.Size = new Size(392, 318);
            PBFoto.SizeMode = PictureBoxSizeMode.Zoom;
            PBFoto.TabIndex = 0;
            PBFoto.TabStop = false;
            PBFoto.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gray;
            panel1.Controls.Add(txtSaldo);
            panel1.Controls.Add(txtFoto);
            panel1.Controls.Add(txtApellido);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(dtpFecha);
            panel1.Controls.Add(rbMujer);
            panel1.Controls.Add(rbHombre);
            panel1.Controls.Add(LSaldo);
            panel1.Controls.Add(LSexo);
            panel1.Controls.Add(LFechaN);
            panel1.Controls.Add(LApellido);
            panel1.Controls.Add(LNombre);
            panel1.Controls.Add(BFoto);
            panel1.Location = new Point(94, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(574, 375);
            panel1.TabIndex = 1;
            // 
            // txtSaldo
            // 
            txtSaldo.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSaldo.Location = new Point(154, 253);
            txtSaldo.Multiline = true;
            txtSaldo.Name = "txtSaldo";
            txtSaldo.Size = new Size(392, 36);
            txtSaldo.TabIndex = 13;
            // 
            // txtFoto
            // 
            txtFoto.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFoto.Location = new Point(154, 316);
            txtFoto.Multiline = true;
            txtFoto.Name = "txtFoto";
            txtFoto.Size = new Size(392, 36);
            txtFoto.TabIndex = 12;
            // 
            // txtApellido
            // 
            txtApellido.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApellido.Location = new Point(163, 93);
            txtApellido.Multiline = true;
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(392, 36);
            txtApellido.TabIndex = 11;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(163, 25);
            txtNombre.Multiline = true;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(392, 36);
            txtNombre.TabIndex = 10;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(273, 141);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(202, 50);
            dtpFecha.TabIndex = 9;
            // 
            // rbMujer
            // 
            rbMujer.AutoSize = true;
            rbMujer.Font = new Font("Papyrus", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbMujer.Location = new Point(344, 197);
            rbMujer.Name = "rbMujer";
            rbMujer.Size = new Size(88, 35);
            rbMujer.TabIndex = 8;
            rbMujer.TabStop = true;
            rbMujer.Text = "Mujer";
            rbMujer.UseVisualStyleBackColor = true;
            // 
            // rbHombre
            // 
            rbHombre.AutoSize = true;
            rbHombre.Font = new Font("Papyrus", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbHombre.Location = new Point(193, 197);
            rbHombre.Name = "rbHombre";
            rbHombre.Size = new Size(106, 35);
            rbHombre.TabIndex = 7;
            rbHombre.TabStop = true;
            rbHombre.Text = "Hombre";
            rbHombre.UseVisualStyleBackColor = true;
            // 
            // LSaldo
            // 
            LSaldo.AutoSize = true;
            LSaldo.Location = new Point(24, 253);
            LSaldo.Name = "LSaldo";
            LSaldo.Size = new Size(102, 44);
            LSaldo.TabIndex = 6;
            LSaldo.Text = "Saldo:";
            // 
            // LSexo
            // 
            LSexo.AutoSize = true;
            LSexo.Location = new Point(32, 197);
            LSexo.Name = "LSexo";
            LSexo.Size = new Size(93, 44);
            LSexo.TabIndex = 5;
            LSexo.Text = "Sexo:";
            // 
            // LFechaN
            // 
            LFechaN.AutoSize = true;
            LFechaN.Location = new Point(24, 150);
            LFechaN.Name = "LFechaN";
            LFechaN.Size = new Size(243, 44);
            LFechaN.TabIndex = 4;
            LFechaN.Text = "Fecha Nacimiento:";
            // 
            // LApellido
            // 
            LApellido.AutoSize = true;
            LApellido.Location = new Point(19, 93);
            LApellido.Name = "LApellido";
            LApellido.Size = new Size(129, 44);
            LApellido.TabIndex = 3;
            LApellido.Text = "Apellido:";
            // 
            // LNombre
            // 
            LNombre.AutoSize = true;
            LNombre.Location = new Point(19, 25);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(124, 44);
            LNombre.TabIndex = 2;
            LNombre.Text = "Nombre:";
            // 
            // BFoto
            // 
            BFoto.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BFoto.ForeColor = Color.Black;
            BFoto.Location = new Point(32, 323);
            BFoto.Name = "BFoto";
            BFoto.Size = new Size(94, 29);
            BFoto.TabIndex = 0;
            BFoto.Text = "Foto";
            BFoto.UseVisualStyleBackColor = true;
            BFoto.Click += BFoto_Click;
            // 
            // BAgregar
            // 
            BAgregar.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BAgregar.ForeColor = Color.Black;
            BAgregar.Image = Properties.Resources.guardar;
            BAgregar.Location = new Point(328, 393);
            BAgregar.Name = "BAgregar";
            BAgregar.Size = new Size(105, 32);
            BAgregar.TabIndex = 2;
            BAgregar.Text = "Agregar";
            BAgregar.UseVisualStyleBackColor = true;
            BAgregar.Click += BAgregar_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(16, 431);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1288, 313);
            dataGridView1.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(18F, 42F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = Properties.Resources.w8;
            ClientSize = new Size(1316, 756);
            Controls.Add(dataGridView1);
            Controls.Add(BAgregar);
            Controls.Add(panel1);
            Controls.Add(PBFoto);
            Font = new Font("Papyrus", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            Margin = new Padding(7, 6, 7, 6);
            Name = "Form1";
            Text = "Formulario con DataGrid";
            ((System.ComponentModel.ISupportInitialize)PBFoto).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox PBFoto;
        private Panel panel1;
        private Button BAgregar;
        private Button BFoto;
        private Label LApellido;
        private Label LNombre;
        private Label LSexo;
        private Label LFechaN;
        private TextBox txtNombre;
        private DateTimePicker dtpFecha;
        private RadioButton rbMujer;
        private RadioButton rbHombre;
        private Label LSaldo;
        private TextBox txtSaldo;
        private TextBox txtFoto;
        private TextBox txtApellido;
        private OpenFileDialog openFileDialog1;
        private DataGridView dataGridView1;
    }
}
