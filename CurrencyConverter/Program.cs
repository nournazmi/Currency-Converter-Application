using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrencyConverter.Forms;

namespace CurrencyConverter
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        break;
                }

                using (MainForm mainForm = new MainForm())
                {
                    Application.Run(mainForm);
                    if (!mainForm.LoggedOut)
                        break;
                }
            }
        }
    }
}
