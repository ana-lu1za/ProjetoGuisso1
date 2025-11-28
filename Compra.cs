using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoGuisso1
{
    public class Compra
    {
        [Required]
        public UInt64 Numero { get; set; }
        private DateTime? _inicio;
        private DateTime? _efetivacao;
        private Decimal _comissao;
        public Estado Estado = Estado.Pendente;

        [Required]
        public Cliente Cliente {  get; set; }

        public DateTime? Inicio
        {
            get
            {
                return _inicio;
            }
            set
            {
                ArgumentNullException.ThrowIfNull(value);

                if (value < DateTime.Today)
                {
                    throw new ArgumentException();
                }
                _inicio = value;
            }
        }

        public DateTime? Efetivacao
        {
            get
            {
                return _efetivacao;
            }
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (value < DateTime.Today) { throw new ArgumentException(); }
                if (Estado == Estado.Pendente) { throw new ArgumentException(); }
                else
                {
                    _efetivacao = value;
                }
                _efetivacao = value;
            }
        }

        public Decimal comissao
        {
            get
            {
                return _comissao;
            }
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                _comissao = value;
            }
        }
        public Decimal CalcularComissao(Decimal comissao)
        {
            return _comissao + (_comissao * 1.1m);
        }

        [Required]
        public List<Pagamento> Pagamento { get; set; }

        [Required]
        public List<Item> Item { get; set; }

        public Boolean ValidarVencimento(Pagamento pagamento)
        {
            if (pagamento.Vencimento <= Efetivacao)
            {
                return true;
            }
            if (pagamento.DataPagamento > pagamento.Vencimento)
            {
                return false;
            }
            return true;
        }

        public Decimal CalcularTotal(Decimal total)
        {
            foreach (Item i in Item)
            {
                total += i.CalcularTotal();
            }
            return total;
        }

        public Decimal CalcularMulta(Pagamento pagamento)
        {
            Decimal taxaMensal = 0.02m;
            int mesesAtraso = 0;
            Decimal multa = 0;

            if (pagamento.DataPagamento > pagamento.Vencimento)
            {
                mesesAtraso = ((pagamento.DataPagamento.Year - pagamento.Vencimento.Year) * 12);
                mesesAtraso += (pagamento.DataPagamento.Month - pagamento.Vencimento.Month);
                mesesAtraso += (pagamento.DataPagamento.Day > pagamento.Vencimento.Day) ? 1 : 0;
            }
            multa = 1 + (taxaMensal * mesesAtraso);
            return multa;
        }
    }
}
