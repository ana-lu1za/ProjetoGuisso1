using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Google.Protobuf.WellKnownTypes;

namespace ProjetoGuisso1
{
    public class Cliente
    {
       

        [Required]
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
        public Boolean ValidarNome(String nome)
        {
            if (nome.Length > 50)
            {
                return false;
            }
            return true;
        }

        [DataType(DataType.PhoneNumber)]
        public String Telefone {  get; set; }
        
        public Boolean ValidarTelefone (String telefone)
        {

            Regex validarTelefone = new Regex(@"^\([0-9]{2}\) 9[0-9]{4}-[0-9]{4}$");

            if (!validarTelefone.IsMatch(telefone))
            {
                return false;
            }
            return true;
        }
        public UInt64? Cpf {  get; set; }
       
        public Boolean ValidarCpf (UInt64 cpf)
        {
            if (cpf == null)
            {
               return false;
            }
            if (cpf > 99999999999) 
            {
                return false; 
            }
            return true;
        }

        public List<Compra> Compra { get; set; }

        public Boolean PodeRealizarNovaCompra(Compra c)
        {
            if (c.Estado == Estado.Pendente)
            {
                return false;
            }
            return true;
        }

    }
}
