# Contacts App - WinUI 3 + PostgreSQL

A full-featured contact management application built with WinUI 3 and PostgreSQL database.

## Features

- **Full CRUD Operations**: Create, read, update, and delete contacts
- **Advanced Search & Filtering**: Real-time search by name, email, phone, or company
- **Category Management**: Organize contacts with color-coded categories/tags
- **Import/Export**: Backup and restore contacts using CSV files
- **Contact Photos**: Add and manage contact profile pictures
- **Input Validation**: Email and phone number format validation
- **Sorting**: Sort contacts by name, company, or date added
- **Modern UI**: WinUI 3 with Mica backdrop, smooth transitions, and responsive design
- **MVVM Architecture**: Clean separation of concerns with ViewModels

## Contact Fields

- Name (First, Last)
- Phone
- Email
- Address (Street, City, State, Zip, Country)
- Company
- Birthday
- Notes
- Photo
- Categories/Tags

## Prerequisites

- Windows 10 version 1809 (build 17763) or later
- .NET 10.0 SDK
- PostgreSQL 12 or later
- Visual Studio 2026 or later (recommended)

## Database Setup

1. **Install PostgreSQL**
   - Download from [https://www.postgresql.org/download/](https://www.postgresql.org/download/)
   - Install with default settings
   - Note your postgres user password

2. **Create Database** (Optional - app creates automatically)
   ```sql
   CREATE DATABASE contactsdb;
   ```

3. **Update Connection String**
   - Default: `Host=localhost;Port=5432;Database=contactsdb;Username=postgres;Password=postgres`
   - Modify in Settings page after launch

## Running the Application

1. **Clone or Open Project**
   ```bash
   cd C:\dotNetProjects\ContactsApp
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

3. **Build the Project**
   ```bash
   dotnet build
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **First Launch**
   - The app will automatically create database tables
   - If connection fails, check Settings page and update connection string
   - Click "Test Connection" to verify database connectivity
   - Click "Initialize Database" to create schema

## Project Structure

```
ContactsApp/
├── Models/              # Data models (Contact, Category, ContactCategory)
├── ViewModels/          # MVVM ViewModels with business logic
├── Views/               # XAML pages and dialogs
│   ├── ContactListPage      # Browse and search contacts
│   ├── ContactDetailPage    # Add/edit contact details
│   ├── SettingsPage         # Database and app settings
│   └── Dialogs/             # CategoryDialog, ImportExportDialog
├── Data/                # Database context and repositories
│   ├── DatabaseContext      # PostgreSQL connection and schema
│   ├── ContactRepository    # Contact CRUD operations
│   └── CategoryRepository   # Category CRUD operations
├── Services/            # Business services
│   ├── DatabaseService      # Database initialization
│   ├── ImportExportService  # CSV import/export
│   └── ValidationService    # Input validation
└── Helpers/             # MVVM helpers (ObservableObject, RelayCommand)
```

## Usage

### Adding a Contact

1. Click "Add Contact" button
2. Fill in contact details (First Name and Last Name are required)
3. Optionally add photo, select categories
4. Click "Save"

### Searching Contacts

- Type in the search box to filter by name, email, phone, or company
- Use the category filter to show only contacts in a specific category
- Use the sort dropdown to change sort order

### Importing Contacts

1. Go to Settings page
2. Click "Import Contacts"
3. Select a CSV file with at least FirstName and LastName columns
4. Contacts will be imported automatically

### Exporting Contacts

1. Go to Settings page
2. Click "Export Contacts"
3. Choose save location
4. All contacts exported to CSV

### Managing Categories

1. Go to Settings page
2. Click "Manage Categories"
3. Add new categories with custom colors
4. Delete unused categories

## CSV Format

### Export Format
The app exports contacts with these columns:
```
FirstName, LastName, Phone, Email, Street, City, State, Zip, Country, Company, Birthday, Notes, Categories
```

### Import Format
Minimum required columns:
- FirstName (required)
- LastName (required)

Optional columns:
- Phone, Email, Street, City, State, Zip, Country, Company, Birthday, Notes

## Technologies Used

- **WinUI 3** - Modern Windows UI framework
- **Windows App SDK 2.2.0** - Windows development platform
- **.NET 10** - Runtime and framework
- **PostgreSQL** - Relational database
- **Npgsql 9.0** - PostgreSQL ADO.NET data provider
- **CommunityToolkit.Mvvm** - MVVM helpers and source generators
- **CsvHelper** - CSV reading/writing library

## Troubleshooting

### Database Connection Failed

1. Verify PostgreSQL is running
2. Check connection string in Settings
3. Ensure database exists (or let app create it)
4. Verify firewall allows port 5432

### Photos Not Displaying

- Photos are stored in: `%LOCALAPPDATA%\Packages\{AppId}\LocalState\Photos`
- Supported formats: JPG, PNG, BMP

### Import Fails

- Ensure CSV has FirstName and LastName columns
- Check CSV encoding (UTF-8 recommended)
- Verify file is not open in another program

## License

This project is for educational and demonstration purposes.

## Author

Built as a full-featured WinUI 3 + PostgreSQL demonstration application.
