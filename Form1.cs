using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace ProjetoGuisso1
{
    public partial class OperadorCaixa : Form
    {

        Cliente clienteSelecionado;
        Compra compraSelecionada;
        Pagamento parcelaSelecionada;
        public OperadorCaixa()
        {
            InitializeComponent();
        }
        private void OperadorCaixa_Load(object sender, EventArgs e)
        {
            cboCliente.DisplayMember = "Nome";

            AutoCompleteStringCollection autoComplete = new AutoCompleteStringCollection();

            cboCliente.Items.Clear();

            using (var context = new Repository())
            {
                foreach (var cliente in context.Clientes)
                {
                    cboCliente.Items.Add(cliente);
                    autoComplete.Add(cliente.Nome);
                }
            }
            cboCliente.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboCliente.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cboCliente.AutoCompleteCustomSource = autoComplete;
        }

        private void cboClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            clienteSelecionado = (Cliente)cboCliente.SelectedItem;

            cboCompra.Items.Clear();

            foreach (var compra in clienteSelecionado.Compra)
            {
                cboCompra.Items.Add(compra);
            }

            cboCompra.DisplayMember = "Numero";
        }

        private void cboCompra_SelectedIndexChanged(Object sender, EventArgs e)
        {
            compraSelecionada = (Compra)cboCompra.SelectedItem;

            cboParcela.Items.Clear();

            foreach (var pagamento in compraSelecionada.Pagamento)
            {
                cboParcela.Items.Add(pagamento);
            }

            cboCompra.DisplayMember = "Pagamento";
        }

        private void ValorMulta(object sender, EventArgs e)
        {
            Compra compra = new Compra();
            Pagamento pagamento = new Pagamento();
            decimal valorMulta = compra.CalcularMulta(pagamento);
            string textoFormatado = valorMulta.ToString("C");
            lblMulta.Text = textoFormatado;
        }

        private void btnConcluir_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(cboCliente.Text))
            {
                lblAviso1.Visible = true;
            }
            if (String.IsNullOrEmpty(cboCompra.Text))
            {
                lblAviso1.Visible = true;
            }
            if (String.IsNullOrEmpty(cboParcela.Text))
            {
                lblAviso1.Visible = true;
            }

        }

        private void cboCliente_TextChanged(object sender, EventArgs e)
        {
            lblAviso1.Visible = false;
        }

        private void cboCompra_TextChanged(object sender, EventArgs e)
        {
            lblAviso2.Visible = false;
        }

        private void cboParcela_TextChanged(object sender, EventArgs e)
        {
            lblAviso3.Visible = false;
        }

    }
}
