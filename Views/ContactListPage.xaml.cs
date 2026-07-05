using ContactsApp.Helpers;
using ContactsApp.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Threading.Tasks;

namespace ContactsApp.Views
{
    public sealed partial class ContactListPage : Page
    {
        public ContactListViewModel ViewModel { get; }

        public ContactListPage()
        {
            InitializeComponent();
            ViewModel = new ContactListViewModel();

            // Wire up events
            ViewModel.OnAddContactRequested = OnAddContact;
            ViewModel.OnEditContactRequested = OnEditContact;
            ViewModel.OnDeleteConfirmationRequested = ShowDeleteConfirmationAsync;

            // Add value converters to resources
            Resources["StringToVisibilityConverter"] = new StringToVisibilityConverter();
            Resources["CountToVisibilityConverter"] = new CountToVisibilityConverter();
            Resources["StringToBoolConverter"] = new StringToBoolConverter();
            Resources["PathToBitmapImageConverter"] = new PathToBitmapImageConverter();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.LoadContactsAsync();
        }

        private void OnAddContact()
        {
            Frame.Navigate(typeof(ContactDetailPage));
        }

        private void OnEditContact(int contactId)
        {
            Frame.Navigate(typeof(ContactDetailPage), contactId);
        }

        private async Task<bool> ShowDeleteConfirmationAsync(string contactName)
        {
            var dialog = new ContentDialog
            {
                Title = "Delete Contact",
                Content = $"Are you sure you want to delete {contactName}?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            return result == ContentDialogResult.Primary;
        }
    }
}
