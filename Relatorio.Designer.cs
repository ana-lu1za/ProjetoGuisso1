namespace ProjetoGuisso1
{
    partial class Relatorio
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
            dateInicio = new DateTimePicker();
            dateFim = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dateInicio
            // 
            dateInicio.Location = new Point(33, 119);
            dateInicio.Name = "dateInicio";
            dateInicio.Size = new Size(200, 33);
            dateInicio.TabIndex = 3;
            // 
            // dateFim
            // 
            dateFim.Location = new Point(273, 119);
            dateFim.Name = "dateFim";
            dateFim.Size = new Size(200, 33);
            dateFim.TabIndex = 4;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(108, 81);
            label2.Name = "label2";
            label2.Size = new Size(35, 25);
            label2.TabIndex = 5;
            label2.Text = "De";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(339, 81);
            label3.Name = "label3";
            label3.Size = new Size(40, 25);
            label3.TabIndex = 6;
            label3.Text = "Até";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(56, 24);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(355, 33);
            textBox1.TabIndex = 7;
            textBox1.Text = "Selecione o período de vendas desejado";
            // 
            // panel1
            // 
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dateFim);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dateInicio);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(504, 318);
            panel1.TabIndex = 8;
            // 
            // Relatorio
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1257, 750);
            Controls.Add(panel1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "Relatorio";
            Text = "Relatorio";
            Load += Relatorio_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DateTimePicker dateInicio;
        private DateTimePicker dateFim;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private Panel panel1;
    }
}