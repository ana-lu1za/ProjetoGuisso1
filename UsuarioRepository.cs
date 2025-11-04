using System;
using Microsoft.EntityFrameworkCore;
using ProjetoSistemaAna;

namespace ProjetoGuisso1
{
    public class UsuarioRepository
    {
        public static void SaveOrUpdate(Usuario u)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    if (u.Id == 0)
                    {
                        dbContext.Usuarios.Add(u);
                    }
                    else
                    {
                        dbContext.Entry(u).State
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

        public static void Delete(Usuario u)
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    dbContext.Usuarios.Attach(u);
                    dbContext.Usuarios.Remove(u);

                    dbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Usuario> FindAll()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Usuarios.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<Usuario> FindAllWithCredencial()
        {
            try
            {
                using (Repository dbContext = new Repository())
                {
                    return dbContext.Usuarios
                        .Include("Credencial")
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
