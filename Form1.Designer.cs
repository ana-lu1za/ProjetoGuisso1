namespace ProjetoGuisso1
{
    partial class OperadorCaixa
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
            cboCliente = new ComboBox();
            cboCompra = new ComboBox();
            cboParcela = new ComboBox();
            btnConcluir = new Button();
            label1 = new Label();
            lblMulta = new Label();
            lblAviso1 = new Label();
            lblAviso2 = new Label();
            lblAviso3 = new Label();
            SuspendLayout();
            // 
            // cboCliente
            // 
            cboCliente.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(97, 31);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(121, 33);
            cboCliente.TabIndex = 0;
            cboCliente.TextChanged += cboCliente_TextChanged;
            // 
            // cboCompra
            // 
            cboCompra.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCompra.FormattingEnabled = true;
            cboCompra.Location = new Point(97, 95);
            cboCompra.Name = "cboCompra";
            cboCompra.Size = new Size(121, 33);
            cboCompra.TabIndex = 1;
            cboCompra.TextChanged += cboCompra_TextChanged;
            // 
            // cboParcela
            // 
            cboParcela.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboParcela.FormattingEnabled = true;
            cboParcela.Location = new Point(97, 163);
            cboParcela.Name = "cboParcela";
            cboParcela.Size = new Size(121, 33);
            cboParcela.TabIndex = 2;
            cboParcela.TextChanged += cboParcela_TextChanged;
            // 
            // btnConcluir
            // 
            btnConcluir.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConcluir.Location = new Point(97, 282);
            btnConcluir.Name = "btnConcluir";
            btnConcluir.Size = new Size(102, 53);
            btnConcluir.TabIndex = 3;
            btnConcluir.Text = "Concluir";
            btnConcluir.UseVisualStyleBackColor = true;
            btnConcluir.Click += btnConcluir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(97, 223);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 4;
            label1.Text = "Multa";
            // 
            // lblMulta
            // 
            lblMulta.AutoSize = true;
            lblMulta.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMulta.Location = new Point(189, 223);
            lblMulta.Name = "lblMulta";
            lblMulta.Size = new Size(56, 25);
            lblMulta.TabIndex = 5;
            lblMulta.Text = "00,00";
            // 
            // lblAviso1
            // 
            lblAviso1.AutoSize = true;
            lblAviso1.ForeColor = Color.Red;
            lblAviso1.Location = new Point(113, 67);
            lblAviso1.Name = "lblAviso1";
            lblAviso1.Size = new Size(96, 15);
            lblAviso1.TabIndex = 6;
            lblAviso1.Text = "Insira um Cliente";
            lblAviso1.Visible = false;
            // 
            // lblAviso2
            // 
            lblAviso2.AutoSize = true;
            lblAviso2.ForeColor = Color.Red;
            lblAviso2.Location = new Point(113, 131);
            lblAviso2.Name = "lblAviso2";
            lblAviso2.Size = new Size(90, 15);
            lblAviso2.TabIndex = 7;
            lblAviso2.Text = "Insira a Compra";
            lblAviso2.Visible = false;
            // 
            // lblAviso3
            // 
            lblAviso3.AutoSize = true;
            lblAviso3.ForeColor = Color.Red;
            lblAviso3.Location = new Point(109, 199);
            lblAviso3.Name = "lblAviso3";
            lblAviso3.Size = new Size(109, 15);
            lblAviso3.TabIndex = 8;
            lblAviso3.Text = "insira o Pagamento";
            lblAviso3.Visible = false;
            // 
            // OperadorCaixa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAviso3);
            Controls.Add(lblAviso2);
            Controls.Add(lblAviso1);
            Controls.Add(lblMulta);
            Controls.Add(label1);
            Controls.Add(btnConcluir);
            Controls.Add(cboParcela);
            Controls.Add(cboCompra);
            Controls.Add(cboCliente);
            Name = "OperadorCaixa";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboCliente;
        private ComboBox cboCompra;
        private ComboBox cboParcela;
        private Button btnConcluir;
        private Label label1;
        private Label lblMulta;
        private Label lblAviso1;
        private Label lblAviso2;
        private Label lblAviso3;
    }
}