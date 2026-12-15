using System;
using System.Globalization;
using System.Windows.Forms;
using SmileDesk.Data;
using SmileDesk.Forms;

namespace SmileDesk
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // a fixed culture so numbers and month names don't depend on the PC's Windows language
            CultureInfo english = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = english;
            CultureInfo.DefaultThreadCurrentUICulture = english;
            CultureInfo.CurrentCulture = english;
            CultureInfo.CurrentUICulture = english;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the database." + Environment.NewLine + ex.Message, "SmileDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // the login stays the main form for the whole run: it hides while the main window is open
            Application.Run(new LoginForm());
        }
    }
}
