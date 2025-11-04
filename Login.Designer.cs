namespace ProjetoGuisso1
{
    partial class Login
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
            pnlLogin = new Panel();
            lblAviso = new Label();
            txtSenha = new TextBox();
            txtNome = new TextBox();
            lblSenha = new Label();
            lblNome = new Label();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLogin.Controls.Add(lblAviso);
            pnlLogin.Controls.Add(txtSenha);
            pnlLogin.Controls.Add(txtNome);
            pnlLogin.Controls.Add(lblSenha);
            pnlLogin.Controls.Add(lblNome);
            pnlLogin.Location = new Point(12, 18);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(290, 95);
            pnlLogin.TabIndex = 0;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.BackColor = Color.Yellow;
            lblAviso.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAviso.ForeColor = Color.Red;
            lblAviso.Location = new Point(79, 70);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(203, 17);
            lblAviso.TabIndex = 4;
            lblAviso.Text = "          Credencial inválida          ";
            lblAviso.Visible = false;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(62, 38);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '●';
            txtSenha.Size = new Size(220, 29);
            txtSenha.TabIndex = 3;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtNome
            // 
            txtNome.AccessibleName = "";
            txtNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(62, 3);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(220, 29);
            txtNome.TabIndex = 2;
            txtNome.TextChanged += txtNome_TextChanged;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(3, 41);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(56, 21);
            lblSenha.TabIndex = 1;
            lblSenha.Text = "Senha:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(3, 6);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(56, 21);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 119);
            Controls.Add(pnlLogin);
            Name = "Login";
            Text = "Login";
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private TextBox txtSenha;
        private TextBox txtNome;
        private Label lblSenha;
        private Label lblNome;
        private Label lblAviso;
    }
}
