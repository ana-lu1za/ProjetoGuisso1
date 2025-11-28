using System;

namespace ProjetoGuisso1
{
    public class Pagamento
    {
        public UInt64 Id { get; set; }
        public DateTime Vencimento { get; set; }
        public DateTime DataPagamento {  get; set; }
        public Decimal MultaAtraso { get; set; }

    }
}
