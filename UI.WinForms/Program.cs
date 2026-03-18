using Application.Core;
using Application.Core.Presenters;
using Infrastructure.Data.Initialization;
using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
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

            try
            {
                // Read connection string from App.config
                string connectionString = GetConnectionStringFromConfig();
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    MessageBox.Show(
                        "Connection string 'MySqlConnection' not found in App.config",
                        "Configuration Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // Initialize database on startup with the connection string
                var initializer = new DatabaseInitializer(connectionString);
                if (!initializer.Initialize())
                {
                    MessageBox.Show(
                        "Failed to initialize database. Please ensure MySQL is installed and running.",
                        "Database Initialization Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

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
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Application startup failed: {ex.Message}",
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string GetConnectionStringFromConfig()
        {
            try
            {
                // App.config is copied to bin folder and renamed to [AppName].exe.config
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string exeConfigPath = Path.Combine(basePath, "UI.WinForms.exe.config");

                // Fallback to App.config if .exe.config doesn't exist
                if (!File.Exists(exeConfigPath))
                {
                    exeConfigPath = Path.Combine(basePath, "App.config");
                }

                if (!File.Exists(exeConfigPath))
                {
                    MessageBox.Show($"Config file not found at:\n{exeConfigPath}", "Debug Info");
                    return null;
                }

                XDocument doc = XDocument.Load(exeConfigPath);
                var connString = doc.Root?.Element("connectionStrings")?.Element("add");

                if (connString != null)
                {
                    return connString.Attribute("connectionString")?.Value;
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading config: {ex.Message}", "Config Error");
                return null;
            }
        }
    }
}
