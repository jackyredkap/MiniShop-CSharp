using MiniShop.Database;
using System;
using System.Windows.Forms;

namespace MiniShop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            DatabaseHelper.CreateDatabase();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmProduct());
        }
    }
}