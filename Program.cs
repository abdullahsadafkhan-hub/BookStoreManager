using System;
using System.Windows.Forms;

namespace BookStoreManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Starting with Login/Register as per Joy's project flow
            Application.Run(new RegisterForm());
        }
    }
}