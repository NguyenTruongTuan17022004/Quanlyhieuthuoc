using System;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Application Loop
            while (true)
            {
                LoginForm login = new LoginForm();
                DialogResult result = login.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // Login Success
                    MainForm main = new MainForm();
                    Application.Run(main);
                    // When main closes, loop continues to login again (if logout) or breaks if exit called explicitly
                    // But if Main allows "Logout", it just closes. 
                    // If Main allows "Exit", it calls Application.Exit() which kills the thread.
                }
                else
                {
                    // User closed Login without logging in
                    break;
                }
            }
        }
    }
}