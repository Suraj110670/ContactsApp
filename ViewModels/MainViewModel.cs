using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ContactsApp.ViewModels
{
    /// <summary>
    /// ViewModel for the main page that manages navigation.
    /// </summary>
    public partial class MainViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _selectedPage = "Contacts";

        public MainViewModel()
        {
            Title = "Contacts App";
        }

        /// <summary>
        /// Navigates to the Contacts page.
        /// </summary>
        [RelayCommand]
        public void NavigateToContacts()
        {
            SelectedPage = "Contacts";
        }

        /// <summary>
        /// Navigates to the Settings page.
        /// </summary>
        [RelayCommand]
        public void NavigateToSettings()
        {
            SelectedPage = "Settings";
        }

        partial void OnSelectedPageChanged(string value)
        {
            OnNavigationRequested?.Invoke(value);
        }

        // Event for view to handle navigation
        public System.Action<string>? OnNavigationRequested;
    }
}
