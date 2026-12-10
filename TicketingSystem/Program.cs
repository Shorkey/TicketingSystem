using System;
using System.Windows.Forms;
using TicketingSystem.Forms;

namespace TicketingSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Catches any error nobody else handled, so the app does not show the raw crash window
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ShowError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowError(e.ExceptionObject as Exception);

            try
            {
                Application.Run(new FrmLogin());
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private static void ShowError(Exception ex)
        {
            string detail = (ex == null) ? "Unknown error." : ex.Message;
            MessageBox.Show("Something went wrong. The details are:\n\n" + detail,
                "Ticketing System", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}