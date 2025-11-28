using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoGuisso1
{
    public partial class Relatorio1 : Form
    {
        private List<Compra> compras;
        public Relatorio1()
        {
            InitializeComponent();
        }

        private void lstCompraEfetivada_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstCompraEfetivada.Items.Clear();
            DateTime dataLimite = DateTime.Now.AddDays(-30);

            var comprasUltimos30Dias = compras.Where(c => c.Efetivacao >= dataLimite).ToList();

            foreach (var compra in comprasUltimos30Dias)
            {
                lstCompraEfetivada.Items.Add(compra.Numero);
            }

        }

        private void lstClientesInadimplentes_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstClientesInadimplentes.Items.Clear();

            var comprasPendentes = compras.Where(c => c.Estado == Estado.Pendente).ToList();

            foreach (var compras  in comprasPendentes )
            {
                lstClientesInadimplentes.Items.Add(compras.Cliente.Nome);
            }
        }
    }
}
