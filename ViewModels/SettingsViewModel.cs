using ContactsApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace ContactsApp.ViewModels
{
    /// <summary>
    /// ViewModel for the settings page.
    /// </summary>
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly ImportExportService _importExportService;

        [ObservableProperty]
        private string _connectionString = "Host=localhost;Port=5432;Database=contactsdb;Username=postgres;Password=postgres";

        [ObservableProperty]
        private string _connectionStatus = "Not tested";

        [ObservableProperty]
        private bool _isConnectionValid;

        public SettingsViewModel()
        {
            _databaseService = DatabaseService.Instance;
            _importExportService = new ImportExportService();
            Title = "Settings";

            // Load current connection string
            ConnectionString = _databaseService.Context.ConnectionString;
        }

        /// <summary>
        /// Tests the database connection.
        /// </summary>
        [RelayCommand]
        public async Task TestConnectionAsync()
        {
            try
            {
                SetBusy(true);
                ConnectionStatus = "Testing...";

                // Update the connection string
                _databaseService.UpdateConnectionString(ConnectionString);

                var isConnected = await _databaseService.TestConnectionAsync();

                if (isConnected)
                {
                    ConnectionStatus = "✓ Connection successful";
                    IsConnectionValid = true;
                    ClearError();
                }
                else
                {
                    ConnectionStatus = "✗ Connection failed";
                    IsConnectionValid = false;
                    SetError("Could not connect to the database. Please check your connection string.");
                }
            }
            catch (Exception ex)
            {
                ConnectionStatus = "✗ Connection failed";
                IsConnectionValid = false;
                SetError($"Connection test failed: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Initializes the database schema.
        /// </summary>
        [RelayCommand]
        public async Task InitializeDatabaseAsync()
        {
            try
            {
                SetBusy(true);

                await _databaseService.InitializeAsync();
                ConnectionStatus = "✓ Database initialized successfully";
                ClearError();
            }
            catch (Exception ex)
            {
                SetError($"Failed to initialize database: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Exports contacts to a CSV file.
        /// </summary>
        [RelayCommand]
        public async Task ExportAsync()
        {
            try
            {
                var filePath = await OnExportFilePickRequested?.Invoke();
                if (string.IsNullOrEmpty(filePath))
                    return;

                SetBusy(true);

                var contacts = await _databaseService.Contacts.GetAllAsync();
                await _importExportService.ExportToCsvAsync(contacts, filePath);

                OnShowMessageRequested?.Invoke("Export Successful", $"Exported {contacts.Count} contacts to {filePath}");
                ClearError();
            }
            catch (Exception ex)
            {
                SetError($"Export failed: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Imports contacts from a CSV file.
        /// </summary>
        [RelayCommand]
        public async Task ImportAsync()
        {
            try
            {
                var filePath = await OnImportFilePickRequested?.Invoke();
                if (string.IsNullOrEmpty(filePath))
                    return;

                SetBusy(true);

                // Validate CSV format
                var isValid = await _importExportService.ValidateCsvFormatAsync(filePath);
                if (!isValid)
                {
                    SetError("Invalid CSV format. The file must contain at least FirstName and LastName columns.");
                    return;
                }

                // Import contacts
                var contacts = await _importExportService.ImportFromCsvAsync(filePath);

                // Save contacts to database
                var importedCount = 0;
                foreach (var contact in contacts)
                {
                    await _databaseService.Contacts.AddAsync(contact);
                    importedCount++;
                }

                OnShowMessageRequested?.Invoke("Import Successful", $"Imported {importedCount} contacts from {filePath}");
                OnImportCompleted?.Invoke();
                ClearError();
            }
            catch (Exception ex)
            {
                SetError($"Import failed: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Saves the connection string.
        /// </summary>
        [RelayCommand]
        public void SaveConnectionString()
        {
            _databaseService.UpdateConnectionString(ConnectionString);
            ConnectionStatus = "Connection string saved. Click 'Test Connection' to verify.";
            IsConnectionValid = false;
        }

        // Events for view to handle
        public Func<Task<string?>>? OnExportFilePickRequested;
        public Func<Task<string?>>? OnImportFilePickRequested;
        public Action<string, string>? OnShowMessageRequested;
        public Action? OnImportCompleted;
    }
}
