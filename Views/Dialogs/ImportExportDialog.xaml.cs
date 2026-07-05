using ContactsApp.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace ContactsApp.Views.Dialogs
{
    public sealed partial class ImportExportDialog : ContentDialog
    {
        private readonly DatabaseService _databaseService;
        private readonly ImportExportService _importExportService;

        public ImportExportDialog()
        {
            InitializeComponent();
            _databaseService = DatabaseService.Instance;
            _importExportService = new ImportExportService();
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var picker = new FileSavePicker();
                picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
                picker.FileTypeChoices.Add("CSV File", new[] { ".csv" });
                picker.SuggestedFileName = $"Contacts_{DateTime.Now:yyyyMMdd}";

                // Initialize with window handle
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

                var file = await picker.PickSaveFileAsync();
                if (file != null)
                {
                    ProgressBar.Visibility = Visibility.Visible;
                    StatusTextBlock.Text = "Exporting contacts...";

                    var contacts = await _databaseService.Contacts.GetAllAsync();
                    await _importExportService.ExportToCsvAsync(contacts, file.Path);

                    ProgressBar.Visibility = Visibility.Collapsed;
                    StatusTextBlock.Text = $"✓ Successfully exported {contacts.Count} contacts";
                }
            }
            catch (Exception ex)
            {
                ProgressBar.Visibility = Visibility.Collapsed;
                StatusTextBlock.Text = $"✗ Export failed: {ex.Message}";
            }
        }

        private async void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add(".csv");
                picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;

                // Initialize with window handle
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

                var file = await picker.PickSingleFileAsync();
                if (file != null)
                {
                    ProgressBar.Visibility = Visibility.Visible;
                    StatusTextBlock.Text = "Importing contacts...";

                    // Validate CSV format
                    var isValid = await _importExportService.ValidateCsvFormatAsync(file.Path);
                    if (!isValid)
                    {
                        ProgressBar.Visibility = Visibility.Collapsed;
                        StatusTextBlock.Text = "✗ Invalid CSV format. Required columns: FirstName, LastName";
                        return;
                    }

                    // Import contacts
                    var contacts = await _importExportService.ImportFromCsvAsync(file.Path);

                    // Save to database
                    var importedCount = 0;
                    foreach (var contact in contacts)
                    {
                        await _databaseService.Contacts.AddAsync(contact);
                        importedCount++;
                    }

                    ProgressBar.Visibility = Visibility.Collapsed;
                    StatusTextBlock.Text = $"✓ Successfully imported {importedCount} contacts";
                }
            }
            catch (Exception ex)
            {
                ProgressBar.Visibility = Visibility.Collapsed;
                StatusTextBlock.Text = $"✗ Import failed: {ex.Message}";
            }
        }
    }
}
