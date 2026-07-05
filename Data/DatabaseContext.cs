using Npgsql;
using System;
using System.Threading.Tasks;

namespace ContactsApp.Data
{
    /// <summary>
    /// Manages PostgreSQL database connections and schema initialization.
    /// </summary>
    public class DatabaseContext
    {
        private string _connectionString = "Host=localhost;Port=5432;Database=contactsdb;Username=postgres;Password=postgres";

        public string ConnectionString
        {
            get => _connectionString;
            set => _connectionString = value;
        }

        /// <summary>
        /// Creates a new database connection.
        /// </summary>
        public NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        /// <summary>
        /// Tests the database connection.
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = CreateConnection();
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Initializes the database schema by creating tables if they don't exist.
        /// </summary>
        public async Task InitializeSchemaAsync()
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();

            // Create Contacts table
            var createContactsTable = @"
                CREATE TABLE IF NOT EXISTS contacts (
                    id SERIAL PRIMARY KEY,
                    first_name VARCHAR(100) NOT NULL,
                    last_name VARCHAR(100) NOT NULL,
                    phone VARCHAR(50),
                    email VARCHAR(255),
                    street VARCHAR(255),
                    city VARCHAR(100),
                    state VARCHAR(50),
                    zip VARCHAR(20),
                    country VARCHAR(100),
                    notes TEXT,
                    photo_path VARCHAR(500),
                    birthday DATE,
                    company VARCHAR(200),
                    created_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    modified_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                );";

            // Create Categories table
            var createCategoriesTable = @"
                CREATE TABLE IF NOT EXISTS categories (
                    id SERIAL PRIMARY KEY,
                    name VARCHAR(100) NOT NULL UNIQUE,
                    color VARCHAR(20) NOT NULL DEFAULT '#0078D4'
                );";

            // Create ContactCategories junction table
            var createContactCategoriesTable = @"
                CREATE TABLE IF NOT EXISTS contact_categories (
                    contact_id INTEGER NOT NULL REFERENCES contacts(id) ON DELETE CASCADE,
                    category_id INTEGER NOT NULL REFERENCES categories(id) ON DELETE CASCADE,
                    PRIMARY KEY (contact_id, category_id)
                );";

            // Create indices for better query performance
            var createIndices = @"
                CREATE INDEX IF NOT EXISTS idx_contacts_first_name ON contacts(first_name);
                CREATE INDEX IF NOT EXISTS idx_contacts_last_name ON contacts(last_name);
                CREATE INDEX IF NOT EXISTS idx_contacts_email ON contacts(email);
                CREATE INDEX IF NOT EXISTS idx_contacts_company ON contacts(company);
                CREATE INDEX IF NOT EXISTS idx_contact_categories_contact_id ON contact_categories(contact_id);
                CREATE INDEX IF NOT EXISTS idx_contact_categories_category_id ON contact_categories(category_id);";

            using var command = connection.CreateCommand();

            // Execute table creation
            command.CommandText = createContactsTable;
            await command.ExecuteNonQueryAsync();

            command.CommandText = createCategoriesTable;
            await command.ExecuteNonQueryAsync();

            command.CommandText = createContactCategoriesTable;
            await command.ExecuteNonQueryAsync();

            command.CommandText = createIndices;
            await command.ExecuteNonQueryAsync();
        }

        /// <summary>
        /// Seeds default categories if the categories table is empty.
        /// </summary>
        public async Task SeedDefaultCategoriesAsync()
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();

            // Check if categories exist
            using var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = "SELECT COUNT(*) FROM categories";
            var count = Convert.ToInt64(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                // Insert default categories
                var defaultCategories = new[]
                {
                    ("Family", "#FF6B6B"),
                    ("Friends", "#4ECDC4"),
                    ("Work", "#45B7D1"),
                    ("Business", "#FFA07A"),
                    ("Personal", "#98D8C8")
                };

                using var insertCommand = connection.CreateCommand();
                foreach (var (name, color) in defaultCategories)
                {
                    insertCommand.CommandText = "INSERT INTO categories (name, color) VALUES (@name, @color)";
                    insertCommand.Parameters.Clear();
                    insertCommand.Parameters.AddWithValue("name", name);
                    insertCommand.Parameters.AddWithValue("color", color);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
