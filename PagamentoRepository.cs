using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProjetoGuisso1
{
    public class PagamentoRepository
    {
        public static void SaveOrUpdate(Pagamento p)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (p.Id == 0)
                    {
                        dbContext.Pagamentos.Add(p);
                    }
                    else
                    {
                        dbContext.Entry(p).State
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
        public static void Delete(Pagamento p)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Pagamentos.Attach(p);
                    dbContext.Remove(p);
                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Pagamento> FindById(UInt64 id)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos
                        .Where(p => p.Id == id)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Pagamento> FindByVencimento(DateTime vencimento)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos
                        .Where(p => p.Vencimento == vencimento)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Pagamento> FindByDataPagamento(DateTime dataPagamento)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos
                        .Where(p => p.DataPagamento == dataPagamento)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Pagamento> FindByMultaAtraso(Decimal multa)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos
                        .Where(p => p.MultaAtraso == multa)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<Pagamento> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Pagamentos.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
