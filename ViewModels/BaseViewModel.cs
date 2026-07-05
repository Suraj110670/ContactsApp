using CommunityToolkit.Mvvm.ComponentModel;

namespace ContactsApp.ViewModels
{
    /// <summary>
    /// Base class for all ViewModels providing common properties and functionality.
    /// </summary>
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private string _title = string.Empty;

        /// <summary>
        /// Sets the busy state and optionally clears error messages.
        /// </summary>
        protected void SetBusy(bool isBusy, bool clearError = true)
        {
            IsBusy = isBusy;
            if (clearError)
            {
                ErrorMessage = string.Empty;
            }
        }

        /// <summary>
        /// Sets an error message and clears the busy state.
        /// </summary>
        protected void SetError(string message)
        {
            ErrorMessage = message;
            IsBusy = false;
        }

        /// <summary>
        /// Clears the error message.
        /// </summary>
        protected void ClearError()
        {
            ErrorMessage = string.Empty;
        }
    }
}
