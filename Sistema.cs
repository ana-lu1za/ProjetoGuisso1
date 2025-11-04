using System;

namespace ProjetoGuisso1
{
    public partial class Sistema : Form
    {
        private static Sistema _instance;

        private Sistema(Usuario u)
        {
            InitializeComponent();

            Text = $"Sys - {u.Nome} - v0.1";

            mnuCadastroUsuario.Enabled = u.Credencial.Administrador;

            tslUltimoAcesso.Text = "Último acesso: " + u.Credencial.UltimoAcesso;
        }

        public static Sistema GetInstance(Usuario u)
        {
            u.Credencial.UltimoAcesso = DateTime.Now;
            _instance = new(u);
            return _instance;
        }

        private bool JanelaAberta()
        {
            return MdiChildren.Any(j => !j.IsDisposed && j.Visible);
        }

        private void Sistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login.GetInstance().Show();
        }

        private void mnuArquivoSair_Click(object sender, EventArgs e)
        {
            Close();

            Login.GetInstance().Show();
        }

        private void mnuCadastroUsuario_Click(object sender, EventArgs e)
        {
            CadastroUsuario cadastroUsuario = CadastroUsuario.GetInstance();
            cadastroUsuario.MdiParent = this;
            cadastroUsuario.WindowState = FormWindowState.Normal;
            cadastroUsuario.BringToFront();
            cadastroUsuario.Show();
        }

        private void mnuRelatorioUsuarios_Click(object sender, EventArgs e)
        {
            RelatorioUsuarios relatorioUsuarios = RelatorioUsuarios.GetInstance();
            relatorioUsuarios.MdiParent = this;
            relatorioUsuarios.BringToFront();
            relatorioUsuarios.WindowState = FormWindowState.Normal;
            relatorioUsuarios.Show();
        }

        private void mnuAjudaSobre_Click(object sender, EventArgs e)
        {
            AjudaSobre ajudaSobre = AjudaSobre.GetInstance();
            ajudaSobre.MdiParent = this;
            ajudaSobre.BringToFront();
            ajudaSobre.WindowState = FormWindowState.Normal;
            ajudaSobre.Show();
        }
    }
}
