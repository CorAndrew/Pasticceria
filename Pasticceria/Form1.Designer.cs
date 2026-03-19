namespace Pasticceria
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
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            txtNome = new TextBox();
            txtTempo = new TextBox();
            txtDiametro = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            comboMarmellata = new ComboBox();
            comboFrolla = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            listBox1 = new ListBox();
            radioDecorazione = new RadioButton();
            radioButton1 = new RadioButton();
            label8 = new Label();
            btnSalva = new Button();
            btnCerca = new Button();
            btnOrdina = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 9);
            label1.Name = "label1";
            label1.Size = new Size(250, 50);
            label1.TabIndex = 0;
            label1.Text = "1001 Crostata";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Yellow;
            panel1.Location = new Point(30, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(100, 300);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(694, 426);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 2;
            label2.Text = "Cordone Andrea";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(513, 94);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(133, 23);
            txtNome.TabIndex = 3;
            // 
            // txtTempo
            // 
            txtTempo.Location = new Point(513, 250);
            txtTempo.Name = "txtTempo";
            txtTempo.Size = new Size(133, 23);
            txtTempo.TabIndex = 4;
            // 
            // txtDiametro
            // 
            txtDiametro.Location = new Point(513, 307);
            txtDiametro.Name = "txtDiametro";
            txtDiametro.Size = new Size(133, 23);
            txtDiametro.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(652, 102);
            label3.Name = "label3";
            label3.Size = new Size(113, 15);
            label3.TabIndex = 6;
            label3.Text = "Nome della crostata";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(652, 258);
            label4.Name = "label4";
            label4.Size = new Size(98, 15);
            label4.TabIndex = 7;
            label4.Text = "Tempo di cottura";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(652, 315);
            label5.Name = "label5";
            label5.Size = new Size(129, 15);
            label5.TabIndex = 8;
            label5.Text = "Diametro della crostata";
            // 
            // comboMarmellata
            // 
            comboMarmellata.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMarmellata.FormattingEnabled = true;
            comboMarmellata.Items.AddRange(new object[] { "Albicocca", "Fragola" });
            comboMarmellata.Location = new Point(513, 203);
            comboMarmellata.Name = "comboMarmellata";
            comboMarmellata.Size = new Size(133, 23);
            comboMarmellata.TabIndex = 9;
            // 
            // comboFrolla
            // 
            comboFrolla.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFrolla.FormattingEnabled = true;
            comboFrolla.Items.AddRange(new object[] { "Classica", "Integrale" });
            comboFrolla.Location = new Point(513, 148);
            comboFrolla.Name = "comboFrolla";
            comboFrolla.Size = new Size(133, 23);
            comboFrolla.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(652, 211);
            label6.Name = "label6";
            label6.Size = new Size(122, 15);
            label6.TabIndex = 11;
            label6.Text = "Tipo della marmellata";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(652, 156);
            label7.Name = "label7";
            label7.Size = new Size(89, 15);
            label7.TabIndex = 12;
            label7.Text = "Tipo della frolla";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(161, 64);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(335, 274);
            listBox1.TabIndex = 13;
            // 
            // radioDecorazione
            // 
            radioDecorazione.Location = new Point(530, 352);
            radioDecorazione.Name = "radioDecorazione";
            radioDecorazione.Size = new Size(58, 34);
            radioDecorazione.TabIndex = 14;
            radioDecorazione.TabStop = true;
            radioDecorazione.Text = "Si";
            radioDecorazione.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.Location = new Point(579, 352);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(58, 34);
            radioButton1.TabIndex = 15;
            radioButton1.TabStop = true;
            radioButton1.Text = "No";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(652, 362);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 16;
            label8.Text = "Decorazioni";
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(30, 392);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(193, 34);
            btnSalva.TabIndex = 17;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // btnCerca
            // 
            btnCerca.Location = new Point(270, 392);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(193, 34);
            btnCerca.TabIndex = 18;
            btnCerca.Text = "Cerca";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // btnOrdina
            // 
            btnOrdina.Location = new Point(495, 392);
            btnOrdina.Name = "btnOrdina";
            btnOrdina.Size = new Size(193, 34);
            btnOrdina.TabIndex = 19;
            btnOrdina.Text = "Ordina per nome";
            btnOrdina.UseVisualStyleBackColor = true;
            btnOrdina.Click += btnOrdina_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleVioletRed;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOrdina);
            Controls.Add(btnCerca);
            Controls.Add(btnSalva);
            Controls.Add(label8);
            Controls.Add(radioButton1);
            Controls.Add(radioDecorazione);
            Controls.Add(listBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(comboFrolla);
            Controls.Add(comboMarmellata);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtDiametro);
            Controls.Add(txtTempo);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private TextBox txtNome;
        private TextBox txtTempo;
        private TextBox txtDiametro;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox comboMarmellata;
        private ComboBox comboFrolla;
        private Label label6;
        private Label label7;
        private ListBox listBox1;
        private RadioButton radioDecorazione;
        private RadioButton radioButton1;
        private Label label8;
        private Button btnSalva;
        private Button btnCerca;
        private Button btnOrdina;
    }
}
