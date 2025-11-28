using System;

namespace ProjetoGuisso1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(Login.GetInstance());
        }
    }
}