using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoGuisso1
{
    public class Produto
    {
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
        public Decimal Preco { get; set; }
        public UInt64 Estoque { get; set; }
        public UInt64 EstoqueMinimo { get; set; } = 10;
        public Boolean Ativo { get; set; } = true;

        //[ForeignKey("categoria_id")]
        //public Categoria Categoria { get; set; }
    }
}
