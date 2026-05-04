namespace DanceDanceRevolution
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
            btnBlu = new Button();
            btnCentro = new Button();
            btnArancione = new Button();
            btnGiallo = new Button();
            btnRosso = new Button();
            lblPunteggio = new Label();
            lblPunti = new Label();
            lblProssima = new Label();
            lblBottone = new Label();
            lblTitolo = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnBlu
            // 
            btnBlu.BackColor = Color.White;
            btnBlu.BackgroundImage = (Image)resources.GetObject("btnBlu.BackgroundImage");
            btnBlu.BackgroundImageLayout = ImageLayout.Zoom;
            btnBlu.Cursor = Cursors.Cross;
            btnBlu.Location = new Point(269, 188);
            btnBlu.Name = "btnBlu";
            btnBlu.Size = new Size(75, 75);
            btnBlu.TabIndex = 0;
            btnBlu.UseVisualStyleBackColor = false;
            btnBlu.Click += btnBlu_Click;
            // 
            // btnCentro
            // 
            btnCentro.BackColor = Color.White;
            btnCentro.Cursor = Cursors.Cross;
            btnCentro.Font = new Font("Franklin Gothic Medium", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCentro.ImageAlign = ContentAlignment.TopCenter;
            btnCentro.Location = new Point(350, 194);
            btnCentro.Name = "btnCentro";
            btnCentro.Size = new Size(111, 69);
            btnCentro.TabIndex = 1;
            btnCentro.Text = ".";
            btnCentro.UseVisualStyleBackColor = false;
            btnCentro.Click += btnCentro_Click;
            // 
            // btnArancione
            // 
            btnArancione.BackColor = Color.White;
            btnArancione.BackgroundImage = (Image)resources.GetObject("btnArancione.BackgroundImage");
            btnArancione.BackgroundImageLayout = ImageLayout.Zoom;
            btnArancione.Cursor = Cursors.Cross;
            btnArancione.Location = new Point(369, 269);
            btnArancione.Name = "btnArancione";
            btnArancione.Size = new Size(75, 75);
            btnArancione.TabIndex = 2;
            btnArancione.UseVisualStyleBackColor = false;
            btnArancione.Click += btnArancione_Click;
            // 
            // btnGiallo
            // 
            btnGiallo.BackColor = Color.White;
            btnGiallo.BackgroundImage = (Image)resources.GetObject("btnGiallo.BackgroundImage");
            btnGiallo.BackgroundImageLayout = ImageLayout.Zoom;
            btnGiallo.Cursor = Cursors.Cross;
            btnGiallo.Location = new Point(369, 113);
            btnGiallo.Name = "btnGiallo";
            btnGiallo.Size = new Size(75, 75);
            btnGiallo.TabIndex = 3;
            btnGiallo.UseVisualStyleBackColor = false;
            btnGiallo.Click += btnGiallo_Click;
            // 
            // btnRosso
            // 
            btnRosso.BackColor = Color.White;
            btnRosso.BackgroundImage = (Image)resources.GetObject("btnRosso.BackgroundImage");
            btnRosso.BackgroundImageLayout = ImageLayout.Zoom;
            btnRosso.Cursor = Cursors.Cross;
            btnRosso.Location = new Point(467, 188);
            btnRosso.Name = "btnRosso";
            btnRosso.Size = new Size(75, 75);
            btnRosso.TabIndex = 4;
            btnRosso.UseVisualStyleBackColor = false;
            btnRosso.Click += btnRosso_Click;
            // 
            // lblPunteggio
            // 
            lblPunteggio.AutoSize = true;
            lblPunteggio.Location = new Point(13, 25);
            lblPunteggio.Name = "lblPunteggio";
            lblPunteggio.Size = new Size(65, 15);
            lblPunteggio.TabIndex = 5;
            lblPunteggio.Text = "Punteggio:";
            // 
            // lblPunti
            // 
            lblPunti.AutoSize = true;
            lblPunti.Location = new Point(129, 25);
            lblPunti.Name = "lblPunti";
            lblPunti.Size = new Size(13, 15);
            lblPunti.TabIndex = 6;
            lblPunti.Text = "0";
            // 
            // lblProssima
            // 
            lblProssima.AutoSize = true;
            lblProssima.Location = new Point(11, 30);
            lblProssima.Name = "lblProssima";
            lblProssima.Size = new Size(58, 15);
            lblProssima.TabIndex = 7;
            lblProssima.Text = "Prossima:";
            // 
            // lblBottone
            // 
            lblBottone.AutoSize = true;
            lblBottone.Location = new Point(88, 30);
            lblBottone.Name = "lblBottone";
            lblBottone.Size = new Size(12, 15);
            lblBottone.TabIndex = 8;
            lblBottone.Text = "-";
            // 
            // lblTitolo
            // 
            lblTitolo.AutoSize = true;
            lblTitolo.BackColor = Color.Transparent;
            lblTitolo.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitolo.ForeColor = Color.Red;
            lblTitolo.Location = new Point(255, 33);
            lblTitolo.Name = "lblTitolo";
            lblTitolo.Size = new Size(296, 25);
            lblTitolo.TabIndex = 9;
            lblTitolo.Text = "Dance Dance Revolution\n";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 192, 255);
            panel1.Controls.Add(lblPunteggio);
            panel1.Controls.Add(lblPunti);
            panel1.Location = new Point(27, 188);
            panel1.Name = "panel1";
            panel1.Size = new Size(165, 75);
            panel1.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(192, 255, 255);
            panel2.Controls.Add(lblProssima);
            panel2.Controls.Add(lblBottone);
            panel2.Location = new Point(613, 188);
            panel2.Name = "panel2";
            panel2.Size = new Size(165, 75);
            panel2.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblTitolo);
            Controls.Add(btnRosso);
            Controls.Add(btnGiallo);
            Controls.Add(btnArancione);
            Controls.Add(btnCentro);
            Controls.Add(btnBlu);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBlu;
        private Button btnCentro;
        private Button btnArancione;
        private Button btnGiallo;
        private Button btnRosso;
        private Label lblPunteggio;
        private Label lblPunti;
        private Label lblProssima;
        private Label lblBottone;
        private Label lblTitolo;
        private Panel panel1;
        private Panel panel2;
    }
}
