using ContactsApp.Models;
using ContactsApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ContactsApp.ViewModels
{
    /// <summary>
    /// ViewModel for the contact list page.
    /// </summary>
    public partial class ContactListViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<Contact> _allContacts;

        [ObservableProperty]
        private ObservableCollection<Contact> _contacts;

        [ObservableProperty]
        private ObservableCollection<Category> _categories;

        [ObservableProperty]
        private Contact? _selectedContact;

        [ObservableProperty]
        private Category? _selectedCategory;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _sortBy = "Name";

        public ContactListViewModel()
        {
            _databaseService = DatabaseService.Instance;
            _contacts = new ObservableCollection<Contact>();
            _allContacts = new ObservableCollection<Contact>();
            _categories = new ObservableCollection<Category>();
            Title = "Contacts";
        }

        /// <summary>
        /// Loads all contacts from the database.
        /// </summary>
        [RelayCommand]
        public async Task LoadContactsAsync()
        {
            try
            {
                SetBusy(true);

                var contacts = await _databaseService.Contacts.GetAllAsync();
                _allContacts.Clear();
                foreach (var contact in contacts)
                {
                    _allContacts.Add(contact);
                }

                ApplyFiltersAndSort();

                // Load categories
                var categories = await _databaseService.Categories.GetAllAsync();
                Categories.Clear();
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                SetError($"Failed to load contacts: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Performs search on contacts.
        /// </summary>
        [RelayCommand]
        public void Search()
        {
            ApplyFiltersAndSort();
        }

        /// <summary>
        /// Filters contacts by selected category.
        /// </summary>
        [RelayCommand]
        public void FilterByCategory()
        {
            ApplyFiltersAndSort();
        }

        /// <summary>
        /// Navigates to add a new contact.
        /// </summary>
        [RelayCommand]
        public void Add()
        {
            // Navigation will be handled by the View
            OnAddContactRequested?.Invoke();
        }

        /// <summary>
        /// Navigates to edit the selected contact.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        public void Edit()
        {
            if (SelectedContact != null)
            {
                OnEditContactRequested?.Invoke(SelectedContact.Id);
            }
        }

        /// <summary>
        /// Deletes the selected contact.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        public async Task DeleteAsync()
        {
            if (SelectedContact == null) return;

            try
            {
                // Confirmation will be handled by the View
                var confirmDelete = await OnDeleteConfirmationRequested?.Invoke(SelectedContact.FullName);
                if (confirmDelete == true)
                {
                    SetBusy(true);
                    await _databaseService.Contacts.DeleteAsync(SelectedContact.Id);
                    await LoadContactsAsync();
                }
            }
            catch (Exception ex)
            {
                SetError($"Failed to delete contact: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private bool CanEditOrDelete() => SelectedContact != null;

        /// <summary>
        /// Sorts the contact list.
        /// </summary>
        [RelayCommand]
        public void Sort()
        {
            ApplyFiltersAndSort();
        }

        /// <summary>
        /// Refreshes the contact list.
        /// </summary>
        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadContactsAsync();
        }

        private void ApplyFiltersAndSort()
        {
            var filteredContacts = _allContacts.AsEnumerable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchLower = SearchText.ToLower();
                filteredContacts = filteredContacts.Where(c =>
                    c.FirstName.ToLower().Contains(searchLower) ||
                    c.LastName.ToLower().Contains(searchLower) ||
                    c.Email.ToLower().Contains(searchLower) ||
                    c.Phone.Contains(searchLower) ||
                    c.Company.ToLower().Contains(searchLower));
            }

            // Apply category filter
            if (SelectedCategory != null)
            {
                filteredContacts = filteredContacts.Where(c =>
                    c.Categories.Any(cat => cat.Id == SelectedCategory.Id));
            }

            // Apply sorting
            filteredContacts = SortBy switch
            {
                "Name" => filteredContacts.OrderBy(c => c.LastName).ThenBy(c => c.FirstName),
                "Company" => filteredContacts.OrderBy(c => c.Company).ThenBy(c => c.LastName),
                "DateAdded" => filteredContacts.OrderByDescending(c => c.CreatedDate),
                _ => filteredContacts.OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
            };

            Contacts.Clear();
            foreach (var contact in filteredContacts)
            {
                Contacts.Add(contact);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            Search();
        }

        partial void OnSelectedCategoryChanged(Category? value)
        {
            FilterByCategory();
        }

        partial void OnSortByChanged(string value)
        {
            Sort();
        }

        partial void OnSelectedContactChanged(Contact? value)
        {
            EditCommand.NotifyCanExecuteChanged();
            DeleteCommand.NotifyCanExecuteChanged();
        }

        // Events for view to handle
        public Action? OnAddContactRequested;
        public Action<int>? OnEditContactRequested;
        public Func<string, Task<bool>>? OnDeleteConfirmationRequested;
    }
}
