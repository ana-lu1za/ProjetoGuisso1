using System;

namespace ProjetoGuisso1
{
    public partial class CadastroUsuario : Form
    {
        private static CadastroUsuario _instance;
        private CadastroUsuario()
        {
            InitializeComponent();
        }

        public static CadastroUsuario GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new CadastroUsuario();
            }
            return _instance;
        }

        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.BeginInvoke((Action)(() => txtEmail.Focus()));
            }
        }

        private void txtEmail_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.BeginInvoke((Action)(() => mskTelefone.Focus()));
            }
        }

        private void mkdTelefone_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.BeginInvoke((Action)(() => txtSenha.Focus()));
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.BeginInvoke((Action)(() => txtRepetirSenha.Focus()));
            }
        }

        private void txtRepetirSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.BeginInvoke((Action)(() => btnSalvar.Focus()));
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var User = UsuarioRepository.FindAllWithCredencial().FirstOrDefault(u =>
                 u.Email == txtEmail.Text);

            Boolean email = UsuarioRepository.FindAllWithCredencial()
                .Any(u => u.Email == txtEmail.Text);

            if (email)
            {
                lblEmailInvalido.Visible = true;

                txtNome.Focus();

                return;
            }

            Usuario u = new Usuario();
            u.Nome = txtNome.Text;
            u.Telefone = mskTelefone.Text;
            u.Email = txtEmail.Text;

            if (txtRepetirSenha.Text != txtSenha.Text)
            {
                lblAvisoSenha.Visible = true;

                mskTelefone.Focus();

                return;
            }

            Credencial c = new Credencial();
            c.Senha = txtSenha.Text;
            c.SenhaCriptografada =
                Credencial.CriptografiaSenha(txtSenha.Text, Credencial.SALT);
            c.Administrador = chkAdmin.Checked;

            u.Credencial = c;

            UsuarioRepository.SaveOrUpdate(u);

            txtNome.Clear();
            txtEmail.Clear();
            mskTelefone.Clear();
            txtSenha.Clear();
            txtRepetirSenha.Clear();
            chkAdmin.Checked = false;
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            lblEmailInvalido.Visible = false;
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            lblAvisoSenha.Visible = false;
        }
    }
}
