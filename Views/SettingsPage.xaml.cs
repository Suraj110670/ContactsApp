using ContactsApp.Helpers;
using ContactsApp.ViewModels;
using ContactsApp.Views.Dialogs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using System;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace ContactsApp.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; }

        public SettingsPage()
        {
            InitializeComponent();
            ViewModel = new SettingsViewModel();

            // Wire up events
            ViewModel.OnExportFilePickRequested = PickExportFileAsync;
            ViewModel.OnImportFilePickRequested = PickImportFileAsync;
            ViewModel.OnShowMessageRequested = ShowMessageAsync;
            ViewModel.OnImportCompleted = OnImportCompleted;

            // Add value converters to resources
            Resources["StringToBoolConverter"] = new StringToBoolConverter();
        }

        private async Task<string?> PickExportFileAsync()
        {
            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.FileTypeChoices.Add("CSV File", new[] { ".csv" });
            picker.SuggestedFileName = $"Contacts_{DateTime.Now:yyyyMMdd}";

            // Initialize with window handle
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var file = await picker.PickSaveFileAsync();
            return file?.Path;
        }

        private async Task<string?> PickImportFileAsync()
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".csv");
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;

            // Initialize with window handle
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var file = await picker.PickSingleFileAsync();
            return file?.Path;
        }

        private async void ShowMessageAsync(string title, string message)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialog.ShowAsync();
        }

        private void OnImportCompleted()
        {
            // Optionally navigate back to contacts page or refresh
        }

        private async void ManageCategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CategoryDialog
            {
                XamlRoot = this.XamlRoot
            };

            await dialog.ShowAsync();
        }
    }
}
