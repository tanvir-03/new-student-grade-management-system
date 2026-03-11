using Application.Core;
using Application.Core.Presenters;
using System;
using UI.WinForms.Forms;

namespace UI.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            // Initialize services
            ServiceFactory.Initialize();

            // Create main form
            var mainForm = new MainForm();

            // Create presenter and wire events
            var mainPresenter = new MainFormPresenter(
                mainForm,
                ServiceFactory.GetStudentService(),
                ServiceFactory.GetGpaService());

            // Pass presenter to form for use in handlers
            mainForm.SetPresenter(mainPresenter);

            // Wire presenter events to form handlers
            mainPresenter.ShowAddStudentForm += (s, e) => mainForm.HandleAddStudent();
            mainPresenter.ShowEditStudentForm += (s, e) => mainForm.HandleEditStudent(e.Student);
            mainPresenter.ShowComputeGpaForm += (s, e) => mainForm.HandleComputeGpa(e.Student);

            mainPresenter.OnViewLoading();

            // Run application
            System.Windows.Forms.Application.Run(mainForm);
        }
    }
}
