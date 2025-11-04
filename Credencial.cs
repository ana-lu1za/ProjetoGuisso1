using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;

namespace ProjetoGuisso1
{
    public class Credencial
    {
        [NotMapped]
        public String Senha { get; set; }

        public String SenhaCriptografada { get; set; }

        public const String SALT = "1fnm6";

        public UInt64 Id {  get; set; }

        public Boolean Administrador { get; set; } = false;

        public static String CriptografiaSenha(String input, String salt)
        {
            String hash = String.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashValue = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(salt + input));

                foreach (byte b in hashValue)
                {
                    hash += $"{b:X2}";
                }
            }

            return hash;
        }

        public DateTime UltimoAcesso { get; set; }

        public Usuario Usuario { get; set; }
    }
}
