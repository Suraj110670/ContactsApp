using ContactsApp.Helpers;
using ContactsApp.Models;
using ContactsApp.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace ContactsApp.Views
{
    public sealed partial class ContactDetailPage : Page
    {
        public ContactDetailViewModel ViewModel { get; }

        public ContactDetailPage()
        {
            InitializeComponent();
            ViewModel = new ContactDetailViewModel();

            // Wire up events
            ViewModel.OnSaveCompleted = OnSaveCompleted;
            ViewModel.OnCancelled = OnCancelled;
            ViewModel.OnPhotoPickRequested = PickPhotoAsync;

            // Add value converters to resources
            Resources["StringToBoolConverter"] = new StringToBoolConverter();
            Resources["DateTimeToDateTimeOffsetConverter"] = new DateTimeToDateTimeOffsetConverter();
            Resources["PathToBitmapImageConverter"] = new PathToBitmapImageConverter();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is int contactId)
            {
                // Edit mode
                await ViewModel.InitializeEditContactAsync(contactId);
                UpdateCategoryToggleButtons();
            }
            else
            {
                // New contact mode
                await ViewModel.InitializeNewContactAsync();
            }
        }

        private void OnSaveCompleted()
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private void OnCancelled()
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private async Task<string?> PickPhotoAsync()
        {
            try
            {
                var picker = new FileOpenPicker();
                picker.FileTypeFilter.Add(".jpg");
                picker.FileTypeFilter.Add(".jpeg");
                picker.FileTypeFilter.Add(".png");
                picker.FileTypeFilter.Add(".bmp");
                picker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;

                // Initialize the picker with the window handle
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

                var file = await picker.PickSingleFileAsync();
                if (file != null)
                {
                    // Copy file to app data folder
                    var appDataFolder = ApplicationData.Current.LocalFolder;
                    var photosFolder = await appDataFolder.CreateFolderAsync("Photos", CreationCollisionOption.OpenIfExists);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.Name)}";
                    var destFile = await file.CopyAsync(photosFolder, fileName, NameCollisionOption.ReplaceExisting);

                    return destFile.Path;
                }
            }
            catch (Exception ex)
            {
                var dialog = new ContentDialog
                {
                    Title = "Error",
                    Content = $"Failed to pick photo: {ex.Message}",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            }

            return null;
        }

        private void CategoryToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton && toggleButton.Tag is Category category)
            {
                ViewModel.ToggleCategory(category);
            }
        }

        private void UpdateCategoryToggleButtons()
        {
            // This would need to be called to sync the toggle button states with selected categories
            // In a real app, you might use x:Bind with a converter or a more sophisticated binding approach
        }
    }
}
