using System;
using Microsoft.EntityFrameworkCore;
using ProjetoGuisso1;

namespace TCDGuisso
{
    public class CompraRepository
    {
        public static void SaveOrUpdate(Compra c)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (c.Numero == 0)
                    {
                        dbContext.Compras.Add(c);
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

        public static void Delete(Compra c)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Compras.Attach(c);
                    dbContext.Compras.Remove(c);

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Compra> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Compra> FindById(UInt64 n)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras
                        .Where(c => c.Numero == n)
                        .ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Compra> FindByIdWithProduto(UInt64 n)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras
                        .Include("Produto")
                        .Where(c => c.Numero == n)
                        .ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Compra> FIndByIdWithCliente(UInt64 n)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras
                        .Include("Cliente")
                        .Where(c => c.Numero == n)
                        .ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Compra> FindByIdWithVendedor(UInt64 n)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Compras
                        .Include("Vendedor")
                        .Where(c => c.Numero == n)
                        .ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static List<Compra> FindByIdWithPagamento(UInt64 pg)
        {
            try
            {
                using (Repository DbContext = new Repository())
                {
                    return DbContext.Compras
                        .Include("Pagamento")
                        .Where(c => c.Numero == pg)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

