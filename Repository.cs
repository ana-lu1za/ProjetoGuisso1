using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;




namespace ProjetoGuisso1
{
    public class Repository : DbContext
    {
        private static readonly String _connectionParams =
        @"server=127.0.0.1;port=3307;uid=root;pwd=;database=projeto1";

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Credencial> Credenciais { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public Repository()
        {
            if (Database.EnsureCreated())
            {
                Usuario admin = new Usuario();
                admin.Nome = "Admin";
                admin.Email = "admin@gmail.com";
                admin.Telefone = "";

                Credencial credencialPadrao = new Credencial();
                credencialPadrao.Senha = "12345";
                credencialPadrao.SenhaCriptografada =
                    Credencial.CriptografiaSenha("12345", Credencial.SALT);
                credencialPadrao.Administrador = true;

                admin.Credencial = credencialPadrao;

                UsuarioRepository.SaveOrUpdate(admin);
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            base.OnConfiguring(optionBuilder);
            optionBuilder.UseMySQL(_connectionParams);
        }
    }
}
