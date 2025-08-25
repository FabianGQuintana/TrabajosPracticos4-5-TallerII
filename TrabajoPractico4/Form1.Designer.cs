namespace TrabajoPractico4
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
            LBNum = new ListBox();
            LDesde = new Label();
            LHasta = new Label();
            TBDesde = new TextBox();
            TBHasta = new TextBox();
            LListaNum = new Label();
            BGenerar = new Button();
            BNumPar = new Button();
            BNumImpares = new Button();
            BNumPrimos = new Button();
            SuspendLayout();
            // 
            // LBNum
            // 
            LBNum.FormattingEnabled = true;
            LBNum.Location = new Point(305, 83);
            LBNum.Name = "LBNum";
            LBNum.Size = new Size(374, 344);
            LBNum.TabIndex = 0;
            // 
            // LDesde
            // 
            LDesde.AutoSize = true;
            LDesde.Location = new Point(12, 83);
            LDesde.Name = "LDesde";
            LDesde.Size = new Size(54, 20);
            LDesde.TabIndex = 1;
            LDesde.Text = "Desde:";
            // 
            // LHasta
            // 
            LHasta.AutoSize = true;
            LHasta.Location = new Point(12, 156);
            LHasta.Name = "LHasta";
            LHasta.Size = new Size(50, 20);
            LHasta.TabIndex = 2;
            LHasta.Text = "Hasta:";
            // 
            // TBDesde
            // 
            TBDesde.Location = new Point(92, 76);
            TBDesde.Multiline = true;
            TBDesde.Name = "TBDesde";
            TBDesde.Size = new Size(125, 34);
            TBDesde.TabIndex = 3;
            // 
            // TBHasta
            // 
            TBHasta.Location = new Point(92, 153);
            TBHasta.Multiline = true;
            TBHasta.Name = "TBHasta";
            TBHasta.Size = new Size(125, 34);
            TBHasta.TabIndex = 4;
            // 
            // LListaNum
            // 
            LListaNum.AutoSize = true;
            LListaNum.Location = new Point(421, 37);
            LListaNum.Name = "LListaNum";
            LListaNum.Size = new Size(126, 20);
            LListaNum.TabIndex = 5;
            LListaNum.Text = "Lista De Numeros";
            LListaNum.Click += label1_Click;
            // 
            // BGenerar
            // 
            BGenerar.Location = new Point(50, 231);
            BGenerar.Name = "BGenerar";
            BGenerar.Size = new Size(175, 29);
            BGenerar.TabIndex = 6;
            BGenerar.Text = "Generar Funcion";
            BGenerar.UseVisualStyleBackColor = true;
            BGenerar.Click += BGenerar_Click;
            // 
            // BNumPar
            // 
            BNumPar.Location = new Point(50, 280);
            BNumPar.Name = "BNumPar";
            BNumPar.Size = new Size(175, 29);
            BNumPar.TabIndex = 7;
            BNumPar.Text = "Numeros Pares";
            BNumPar.UseVisualStyleBackColor = true;
            BNumPar.Click += BNumPar_Click;
            // 
            // BNumImpares
            // 
            BNumImpares.Location = new Point(50, 327);
            BNumImpares.Name = "BNumImpares";
            BNumImpares.Size = new Size(175, 29);
            BNumImpares.TabIndex = 8;
            BNumImpares.Text = "Numeros Impares";
            BNumImpares.UseVisualStyleBackColor = true;
            BNumImpares.Click += BImpar_Click;
            // 
            // BNumPrimos
            // 
            BNumPrimos.Location = new Point(50, 376);
            BNumPrimos.Name = "BNumPrimos";
            BNumPrimos.Size = new Size(175, 29);
            BNumPrimos.TabIndex = 9;
            BNumPrimos.Text = "Numeros Primos";
            BNumPrimos.UseVisualStyleBackColor = true;
            BNumPrimos.Click += BPrimo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(739, 450);
            Controls.Add(BNumPrimos);
            Controls.Add(BNumImpares);
            Controls.Add(BNumPar);
            Controls.Add(BGenerar);
            Controls.Add(LListaNum);
            Controls.Add(TBHasta);
            Controls.Add(TBDesde);
            Controls.Add(LHasta);
            Controls.Add(LDesde);
            Controls.Add(LBNum);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox LBNum;
        private Label LDesde;
        private Label LHasta;
        private TextBox TBDesde;
        private TextBox TBHasta;
        private Label LListaNum;
        private Button BGenerar;
        private Button BNumPar;
        private Button BNumImpares;
        private Button BNumPrimos;
    }
}
