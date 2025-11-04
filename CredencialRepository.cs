using System;
using Microsoft.EntityFrameworkCore;
using ProjetoSistemaAna;

namespace ProjetoGuisso1
{
    public class CredencialRepository
    {
        public static void SaveOrUpdate(Credencial c)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (c.Id == 0)
                    {
                        dbContext.Credenciais.Add(c);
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

        public static void Delete(Credencial c)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Credenciais.Attach(c);
                    dbContext.Credenciais.Remove(c);

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Credencial> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Credenciais.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
