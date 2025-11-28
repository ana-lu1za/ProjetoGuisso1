using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProjetoGuisso1
{
    public class ClienteRepository
    {
        public static void SaveOrUpdate(Cliente c)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (c.Id == 0)
                    {
                        dbContext.Clientes.Add(c);
                    }
                    else
                    {
                        dbContext.Entry(c).State
                           = EntityState.Modified;
                    }
                        dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void Delete(Cliente c)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Attach(c);
                    dbContext.Remove(c);
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Cliente> FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes
                        .Where(c => c.Id == id)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Cliente> FindByPartialName(String nome)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes
                        .Include("Compra")
                        .Where(c => c.Nome.Contains(nome))
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Cliente> FindByTelefone(String telefone)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes
                        .Where(c => c.Telefone == telefone)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Cliente> FindByCpf(UInt64 cpf)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes
                        .Where(c => c.Cpf == cpf)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Cliente> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Clientes.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
