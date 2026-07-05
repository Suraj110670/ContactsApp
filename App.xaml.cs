using ContactsApp.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ContactsApp
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        public static Window? MainWindow { get; private set; }

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();

            // Add global exception handler
            this.UnhandledException += App_UnhandledException;
        }

        private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            // Log the exception
            System.Diagnostics.Debug.WriteLine($"Unhandled exception: {e.Exception}");

            // Mark as handled to prevent app crash
            e.Handled = true;

            // Show error dialog
            try
            {
                if (MainWindow?.Content?.XamlRoot != null)
                {
                    var dialog = new ContentDialog
                    {
                        Title = "Error",
                        Content = $"An error occurred:\n\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                        CloseButtonText = "OK",
                        XamlRoot = MainWindow.Content.XamlRoot
                    };
                    _ = dialog.ShowAsync();
                }
            }
            catch
            {
                // Fallback if dialog fails
            }
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            MainWindow = _window;

            // Initialize database
            try
            {
                var dbService = DatabaseService.Instance;
                await dbService.InitializeAsync();
            }
            catch (Exception ex)
            {
                // Show error dialog to user
                var dialog = new ContentDialog
                {
                    Title = "Database Connection Error",
                    Content = $"Failed to connect to the database:\n\n{ex.Message}\n\nPlease check your database connection settings in the Settings page.",
                    CloseButtonText = "OK",
                    XamlRoot = _window.Content?.XamlRoot
                };

                // We need to wait for the window to be fully loaded
                _window.Activate();
                await System.Threading.Tasks.Task.Delay(100);

                if (_window.Content?.XamlRoot != null)
                {
                    await dialog.ShowAsync();
                }
            }

            _window.Activate();
        }
    }
}
