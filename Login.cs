using System;

namespace ProjetoGuisso1
{
    public partial class Login : Form
    {
        private static Login _instance;
        private Login()
        {
            InitializeComponent();
        }

        public static Login GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Login();
            }

            return _instance;
        }

        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
                txtSenha.SelectAll();
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                var User = UsuarioRepository.FindAllWithCredencial().FirstOrDefault(u => txtNome.Text == u.Email &&
                        Credencial.CriptografiaSenha(txtSenha.Text, Credencial.SALT)
                        == u.Credencial.SenhaCriptografada);

                if (User != null)
                {
                    User.Credencial.UltimoAcesso = DateTime.Now;    

                    txtNome.Clear();
                    txtSenha.Clear();
                    txtNome.Focus();

                    Hide();

                    Sistema.GetInstance(User).Show();
                }
                else
                {
                    txtSenha.Clear();
                    txtNome.Clear();
                    txtNome.Focus();

                    lblAviso.Visible = true;
                }
            }
        }
        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            lblAviso.Visible = false;
        }
    }
}
