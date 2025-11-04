using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoGuisso1
{
    public class Usuario
    {
        private String? _nome;
        private String? _email;
        private String? _telefone;
        private Credencial _credencial;

        public UInt64 Id { get; set; }

        [Required]
        [MaxLength(45)]
        public String? Nome
        {
            get => _nome;
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nome não pode esee nulo");
                }

                if (value.Length > 45)
                {
                    throw new ArgumentException("Nome Inválido");
                }

                _nome = value;
            }
        }

        [Required]
        [MaxLength(250)]
        public String? Email
        {
            get => _email;
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Email não pode ser nulo");
                }

                if (value.Length > 250)
                {
                    throw new ArgumentException("Email inválido");
                }

                _email = value;
            }
        }

        [Required]
        [MaxLength(14)]
        public String? Telefone
        {
            get => _telefone;
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Telefone não pode ser nulo");
                }
                
                if(value.Length > 15)
                {
                    throw new ArgumentException("Telefone inválido");
                }

                _telefone = value;
            }
        }

        [ForeignKey("credencial_id")]
        public Credencial Credencial {
            get => _credencial;
            set
            {
                value.Usuario = this;
                _credencial = value;
            }
        }
    }
}
