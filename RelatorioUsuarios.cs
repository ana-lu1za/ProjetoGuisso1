using System;

namespace ProjetoGuisso1
{
    public partial class RelatorioUsuarios : Form
    {
        private static RelatorioUsuarios _instance;
        private RelatorioUsuarios()
        {
            InitializeComponent();

            BuscarUsuarios();
            lstUsuarios.SelectedIndexChanged += lstUsuarios_SelectedIndexChanged;
        }

        public static RelatorioUsuarios GetInstance()
        {
            if(_instance == null || _instance.IsDisposed)
            {
                _instance = new RelatorioUsuarios();
            }

            return _instance;
        }

        public void BuscarUsuarios()
        {
            lstDados.Items.Clear();

            foreach (Usuario u in UsuarioRepository.FindAllWithCredencial())
            {
                lstUsuarios.Items.Add(u);
            }

            lstUsuarios.DisplayMember = "Nome";
        }

        private void lstUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstDados.Items.Clear();

            if (lstUsuarios.SelectedItem is Usuario u)
            {
                lstDados.Items.Add("Id: " + u.Id);
                lstDados.Items.Add("Nome: " + u.Nome);
                lstDados.Items.Add("Email: " + u.Email);
                lstDados.Items.Add("Telefone: " + u.Telefone);
                lstDados.Items.Add("Administrador: " + u.Credencial.Administrador);
                lstDados.Items.Add("Último acesso: " + u.Credencial.
                    UltimoAcesso.ToString("dd/MM/yyyy HH:mm:ss"));
            }
        }
    }
}
