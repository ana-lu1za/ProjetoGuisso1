using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoGuisso1
{
    public class Item
    {
        public UInt32 Quantidade { get; set; }
        public Decimal PrecoUnitario { get; set; }
        public Decimal Desconto { get; set; }

        [Required]
        public Produto Produto { get; set; }

        public UInt64 ProdutoId { get; set; }
        [Required]
        public Compra Compra { get; set; }

        public UInt64 CompraId { get; set; }

        public Decimal CalcularTotal()
        {
            Decimal total = Quantidade * PrecoUnitario;
            return total - (total * Desconto);
        }
    }
}
