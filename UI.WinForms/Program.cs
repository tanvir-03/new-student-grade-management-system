using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.WinForms.Forms;
using UI.WinForms.Presenters;

namespace UI.WinForms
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

            // Create main form
            var mainForm = new MainForm();

            // Create presenter and wire events
            var mainPresenter = new MainFormPresenter(mainForm);
            mainPresenter.OnViewLoading();

            // Run application
            Application.Run(mainForm);
        }
    }
}
