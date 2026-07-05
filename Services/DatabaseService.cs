using System;
using System.Threading.Tasks;

namespace ContactsApp.Services
{
    /// <summary>
    /// Central database service that manages database initialization and provides access to repositories.
    /// </summary>
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        private readonly Data.DatabaseContext _context;
        private readonly Data.ContactRepository _contactRepository;
        private readonly Data.CategoryRepository _categoryRepository;

        private DatabaseService()
        {
            _context = new Data.DatabaseContext();
            _contactRepository = new Data.ContactRepository(_context);
            _categoryRepository = new Data.CategoryRepository(_context);
        }

        public static DatabaseService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DatabaseService();
                }
                return _instance;
            }
        }

        public Data.DatabaseContext Context => _context;
        public Data.ContactRepository Contacts => _contactRepository;
        public Data.CategoryRepository Categories => _categoryRepository;

        /// <summary>
        /// Initializes the database by creating schema and seeding default data.
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                await _context.InitializeSchemaAsync();
                await _context.SeedDefaultCategoriesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to initialize database: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tests the database connection.
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            return await _context.TestConnectionAsync();
        }

        /// <summary>
        /// Updates the connection string and reinitializes repositories.
        /// </summary>
        public void UpdateConnectionString(string connectionString)
        {
            _context.ConnectionString = connectionString;
        }

        /// <summary>
        /// Seeds sample contacts for testing and development purposes.
        /// </summary>
        public async Task SeedSampleDataAsync()
        {
            try
            {
                // Check if contacts already exist
                var existingContacts = await _contactRepository.GetAllAsync();
                if (existingContacts.Count > 0)
                {
                    return; // Don't seed if data already exists
                }

                // Get categories
                var categories = await _categoryRepository.GetAllAsync();

                // Sample contacts
                var sampleContacts = new[]
                {
                    new Models.Contact
                    {
                        FirstName = "John",
                        LastName = "Doe",
                        Email = "john.doe@example.com",
                        Phone = "(555) 123-4567",
                        Company = "Acme Corporation",
                        Street = "123 Main St",
                        City = "New York",
                        State = "NY",
                        Zip = "10001",
                        Country = "USA",
                        Birthday = new DateTime(1985, 5, 15),
                        Notes = "Important client contact",
                        Categories = categories.Count > 0 ? new System.Collections.Generic.List<Models.Category> { categories[0] } : new System.Collections.Generic.List<Models.Category>()
                    },
                    new Models.Contact
                    {
                        FirstName = "Jane",
                        LastName = "Smith",
                        Email = "jane.smith@techcorp.com",
                        Phone = "(555) 234-5678",
                        Company = "TechCorp Industries",
                        Street = "456 Oak Avenue",
                        City = "San Francisco",
                        State = "CA",
                        Zip = "94102",
                        Country = "USA",
                        Birthday = new DateTime(1990, 8, 22),
                        Notes = "Met at tech conference 2023",
                        Categories = categories.Count > 1 ? new System.Collections.Generic.List<Models.Category> { categories[1] } : new System.Collections.Generic.List<Models.Category>()
                    },
                    new Models.Contact
                    {
                        FirstName = "Robert",
                        LastName = "Johnson",
                        Email = "robert.j@email.com",
                        Phone = "(555) 345-6789",
                        Company = "Johnson & Associates",
                        Street = "789 Pine Street",
                        City = "Chicago",
                        State = "IL",
                        Zip = "60601",
                        Country = "USA",
                        Birthday = new DateTime(1978, 12, 3),
                        Notes = "Family friend",
                        Categories = categories.Count > 2 ? new System.Collections.Generic.List<Models.Category> { categories[2] } : new System.Collections.Generic.List<Models.Category>()
                    },
                    new Models.Contact
                    {
                        FirstName = "Emily",
                        LastName = "Williams",
                        Email = "emily.williams@design.studio",
                        Phone = "(555) 456-7890",
                        Company = "Creative Design Studio",
                        Street = "321 Elm Boulevard",
                        City = "Austin",
                        State = "TX",
                        Zip = "73301",
                        Country = "USA",
                        Birthday = new DateTime(1992, 3, 17),
                        Notes = "Freelance designer, prefers email contact",
                        Categories = categories.Count > 3 ? new System.Collections.Generic.List<Models.Category> { categories[3] } : new System.Collections.Generic.List<Models.Category>()
                    },
                    new Models.Contact
                    {
                        FirstName = "Michael",
                        LastName = "Brown",
                        Email = "mbrown@consulting.com",
                        Phone = "(555) 567-8901",
                        Company = "Global Consulting Group",
                        Street = "654 Maple Drive",
                        City = "Seattle",
                        State = "WA",
                        Zip = "98101",
                        Country = "USA",
                        Birthday = new DateTime(1983, 11, 28),
                        Notes = "Senior consultant, available Monday-Friday",
                        Categories = categories.Count > 4 ? new System.Collections.Generic.List<Models.Category> { categories[4] } : new System.Collections.Generic.List<Models.Category>()
                    }
                };

                // Add sample contacts
                foreach (var contact in sampleContacts)
                {
                    await _contactRepository.AddAsync(contact);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to seed sample data: {ex.Message}", ex);
            }
        }
    }
}
