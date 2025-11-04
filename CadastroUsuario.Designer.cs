namespace ProjetoGuisso1
{
    partial class CadastroUsuario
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
            lblNome = new Label();
            lblEmail = new Label();
            lblTelefone = new Label();
            pnlCadastroUsuario = new Panel();
            lblAvisoSenha = new Label();
            txtRepetirSenha = new TextBox();
            lblRepetirSenha = new Label();
            lblEmailInvalido = new Label();
            btnSalvar = new Button();
            chkAdmin = new CheckBox();
            mskTelefone = new MaskedTextBox();
            txtSenha = new TextBox();
            lblSenha = new Label();
            txtEmail = new TextBox();
            txtNome = new TextBox();
            pnlCadastroUsuario.SuspendLayout();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(17, 6);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(56, 21);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(16, 41);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(57, 21);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "E-mail:";
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTelefone.Location = new Point(3, 76);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(70, 21);
            lblTelefone.TabIndex = 2;
            lblTelefone.Text = "Telefone:";
            // 
            // pnlCadastroUsuario
            // 
            pnlCadastroUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCadastroUsuario.Controls.Add(lblAvisoSenha);
            pnlCadastroUsuario.Controls.Add(txtRepetirSenha);
            pnlCadastroUsuario.Controls.Add(lblRepetirSenha);
            pnlCadastroUsuario.Controls.Add(lblEmailInvalido);
            pnlCadastroUsuario.Controls.Add(btnSalvar);
            pnlCadastroUsuario.Controls.Add(chkAdmin);
            pnlCadastroUsuario.Controls.Add(mskTelefone);
            pnlCadastroUsuario.Controls.Add(txtSenha);
            pnlCadastroUsuario.Controls.Add(lblSenha);
            pnlCadastroUsuario.Controls.Add(txtEmail);
            pnlCadastroUsuario.Controls.Add(txtNome);
            pnlCadastroUsuario.Controls.Add(lblTelefone);
            pnlCadastroUsuario.Controls.Add(lblEmail);
            pnlCadastroUsuario.Controls.Add(lblNome);
            pnlCadastroUsuario.Location = new Point(12, 12);
            pnlCadastroUsuario.Name = "pnlCadastroUsuario";
            pnlCadastroUsuario.Size = new Size(269, 274);
            pnlCadastroUsuario.TabIndex = 3;
            // 
            // lblAvisoSenha
            // 
            lblAvisoSenha.AutoSize = true;
            lblAvisoSenha.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvisoSenha.ForeColor = Color.Red;
            lblAvisoSenha.Location = new Point(12, 225);
            lblAvisoSenha.Name = "lblAvisoSenha";
            lblAvisoSenha.Size = new Size(229, 15);
            lblAvisoSenha.TabIndex = 15;
            lblAvisoSenha.Text = "Senhas não coincidem. Tente Novamente!";
            lblAvisoSenha.Visible = false;
            // 
            // txtRepetirSenha
            // 
            txtRepetirSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRepetirSenha.Location = new Point(117, 147);
            txtRepetirSenha.Name = "txtRepetirSenha";
            txtRepetirSenha.Size = new Size(148, 29);
            txtRepetirSenha.TabIndex = 14;
            txtRepetirSenha.KeyUp += txtRepetirSenha_KeyUp;
            // 
            // lblRepetirSenha
            // 
            lblRepetirSenha.AutoSize = true;
            lblRepetirSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepetirSenha.Location = new Point(3, 150);
            lblRepetirSenha.Name = "lblRepetirSenha";
            lblRepetirSenha.RightToLeft = RightToLeft.No;
            lblRepetirSenha.Size = new Size(108, 21);
            lblRepetirSenha.TabIndex = 13;
            lblRepetirSenha.Text = "Repetir senha:";
            // 
            // lblEmailInvalido
            // 
            lblEmailInvalido.AutoSize = true;
            lblEmailInvalido.BackColor = Color.Transparent;
            lblEmailInvalido.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmailInvalido.ForeColor = Color.Red;
            lblEmailInvalido.Location = new Point(12, 210);
            lblEmailInvalido.Name = "lblEmailInvalido";
            lblEmailInvalido.Size = new Size(204, 15);
            lblEmailInvalido.TabIndex = 12;
            lblEmailInvalido.Text = "Já existe um usuário com esse e-mail.";
            lblEmailInvalido.Visible = false;
            // 
            // btnSalvar
            // 
            btnSalvar.AutoSize = true;
            btnSalvar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(191, 240);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 31);
            btnSalvar.TabIndex = 11;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // chkAdmin
            // 
            chkAdmin.AutoSize = true;
            chkAdmin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkAdmin.Location = new Point(79, 182);
            chkAdmin.Name = "chkAdmin";
            chkAdmin.Size = new Size(129, 25);
            chkAdmin.TabIndex = 10;
            chkAdmin.Text = "Administrador";
            chkAdmin.UseVisualStyleBackColor = true;
            // 
            // mskTelefone
            // 
            mskTelefone.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mskTelefone.Location = new Point(79, 73);
            mskTelefone.Mask = "(00) 00000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(148, 29);
            mskTelefone.TabIndex = 9;
            mskTelefone.KeyUp += mkdTelefone_KeyUp;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(79, 108);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(148, 29);
            txtSenha.TabIndex = 8;
            txtSenha.TextChanged += txtSenha_TextChanged;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(17, 111);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(56, 21);
            lblSenha.TabIndex = 6;
            lblSenha.Text = "Senha:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(79, 38);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(186, 29);
            txtEmail.TabIndex = 4;
            txtEmail.TextChanged += txtEmail_TextChanged;
            txtEmail.KeyUp += txtEmail_KeyUp;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(79, 3);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(186, 29);
            txtNome.TabIndex = 3;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // CadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(293, 298);
            Controls.Add(pnlCadastroUsuario);
            Name = "CadastroUsuario";
            Text = "CadastroUsuario";
            pnlCadastroUsuario.ResumeLayout(false);
            pnlCadastroUsuario.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNome;
        private Label lblEmail;
        private Label lblTelefone;
        private Panel pnlCadastroUsuario;
        private TextBox txtEmail;
        private TextBox txtNome;
        private Label lblSenha;
        private MaskedTextBox mskTelefone;
        private TextBox txtSenha;
        private CheckBox chkAdmin;
        private Button btnSalvar;
        private Label lblEmailInvalido;
        private TextBox txtRepetirSenha;
        private Label lblRepetirSenha;
        private Label lblAvisoSenha;
    }
}