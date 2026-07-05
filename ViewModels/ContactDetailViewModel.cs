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
    /// ViewModel for adding or editing a contact.
    /// </summary>
    public partial class ContactDetailViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly ValidationService _validationService;
        private int? _contactId;

        [ObservableProperty]
        private string _firstName = string.Empty;

        [ObservableProperty]
        private string _lastName = string.Empty;

        [ObservableProperty]
        private string _phone = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _street = string.Empty;

        [ObservableProperty]
        private string _city = string.Empty;

        [ObservableProperty]
        private string _state = string.Empty;

        [ObservableProperty]
        private string _zip = string.Empty;

        [ObservableProperty]
        private string _country = string.Empty;

        [ObservableProperty]
        private string _notes = string.Empty;

        [ObservableProperty]
        private string _photoPath = string.Empty;

        [ObservableProperty]
        private DateTime? _birthday;

        [ObservableProperty]
        private string _company = string.Empty;

        [ObservableProperty]
        private ObservableCollection<Category> _availableCategories;

        [ObservableProperty]
        private ObservableCollection<Category> _selectedCategories;

        [ObservableProperty]
        private string _validationErrors = string.Empty;

        public bool IsEditMode => _contactId.HasValue;

        public ContactDetailViewModel()
        {
            _databaseService = DatabaseService.Instance;
            _validationService = new ValidationService();
            _availableCategories = new ObservableCollection<Category>();
            _selectedCategories = new ObservableCollection<Category>();
            Title = "New Contact";
        }

        /// <summary>
        /// Initializes the view model for a new contact.
        /// </summary>
        public async Task InitializeNewContactAsync()
        {
            _contactId = null;
            Title = "New Contact";
            await LoadCategoriesAsync();
        }

        /// <summary>
        /// Initializes the view model for editing an existing contact.
        /// </summary>
        public async Task InitializeEditContactAsync(int contactId)
        {
            try
            {
                SetBusy(true);
                _contactId = contactId;
                Title = "Edit Contact";

                await LoadCategoriesAsync();

                var contact = await _databaseService.Contacts.GetByIdAsync(contactId);
                if (contact != null)
                {
                    FirstName = contact.FirstName;
                    LastName = contact.LastName;
                    Phone = contact.Phone;
                    Email = contact.Email;
                    Street = contact.Street;
                    City = contact.City;
                    State = contact.State;
                    Zip = contact.Zip;
                    Country = contact.Country;
                    Notes = contact.Notes;
                    PhotoPath = contact.PhotoPath;
                    Birthday = contact.Birthday;
                    Company = contact.Company;

                    // Set selected categories
                    SelectedCategories.Clear();
                    foreach (var category in contact.Categories)
                    {
                        var matchingCategory = AvailableCategories.FirstOrDefault(c => c.Id == category.Id);
                        if (matchingCategory != null)
                        {
                            SelectedCategories.Add(matchingCategory);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetError($"Failed to load contact: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Saves the contact (add or update).
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanSave))]
        public async Task SaveAsync()
        {
            if (!Validate())
            {
                return;
            }

            try
            {
                SetBusy(true);

                var contact = new Contact
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Phone = Phone,
                    Email = Email,
                    Street = Street,
                    City = City,
                    State = State,
                    Zip = Zip,
                    Country = Country,
                    Notes = Notes,
                    PhotoPath = PhotoPath,
                    Birthday = Birthday,
                    Company = Company,
                    Categories = SelectedCategories.ToList()
                };

                if (IsEditMode && _contactId.HasValue)
                {
                    contact.Id = _contactId.Value;
                    await _databaseService.Contacts.UpdateAsync(contact);
                }
                else
                {
                    await _databaseService.Contacts.AddAsync(contact);
                }

                OnSaveCompleted?.Invoke();
            }
            catch (Exception ex)
            {
                SetError($"Failed to save contact: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Cancels the operation and returns to the previous page.
        /// </summary>
        [RelayCommand]
        public void Cancel()
        {
            OnCancelled?.Invoke();
        }

        /// <summary>
        /// Adds or changes the contact photo.
        /// </summary>
        [RelayCommand]
        public async Task AddPhotoAsync()
        {
            var photoPath = await OnPhotoPickRequested?.Invoke();
            if (!string.IsNullOrEmpty(photoPath))
            {
                PhotoPath = photoPath;
            }
        }

        /// <summary>
        /// Toggles a category selection.
        /// </summary>
        [RelayCommand]
        public void ToggleCategory(Category category)
        {
            if (SelectedCategories.Contains(category))
            {
                SelectedCategories.Remove(category);
            }
            else
            {
                SelectedCategories.Add(category);
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _databaseService.Categories.GetAllAsync();
                AvailableCategories.Clear();
                foreach (var category in categories)
                {
                    AvailableCategories.Add(category);
                }
            }
            catch (Exception ex)
            {
                SetError($"Failed to load categories: {ex.Message}");
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(FirstName) && !string.IsNullOrWhiteSpace(LastName);
        }

        private bool Validate()
        {
            var errors = new System.Collections.Generic.List<string>();

            if (!_validationService.ValidateRequiredFields(FirstName, LastName))
            {
                errors.Add("First name and last name are required.");
            }

            if (!string.IsNullOrWhiteSpace(Email) && !_validationService.IsValidEmail(Email))
            {
                errors.Add(_validationService.GetValidationMessage("Email", Email));
            }

            if (!string.IsNullOrWhiteSpace(Phone) && !_validationService.IsValidPhone(Phone))
            {
                errors.Add(_validationService.GetValidationMessage("Phone", Phone));
            }

            ValidationErrors = string.Join("\n", errors);
            return errors.Count == 0;
        }

        partial void OnFirstNameChanged(string value)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        partial void OnLastNameChanged(string value)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        // Events for view to handle
        public Action? OnSaveCompleted;
        public Action? OnCancelled;
        public Func<Task<string?>>? OnPhotoPickRequested;
    }
}
