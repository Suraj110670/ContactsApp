using ContactsApp.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContactsApp.Data
{
    /// <summary>
    /// Repository for managing contact data operations.
    /// </summary>
    public class ContactRepository
    {
        private readonly DatabaseContext _context;

        public ContactRepository(DatabaseContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all contacts from the database.
        /// </summary>
        public async Task<List<Contact>> GetAllAsync()
        {
            var contacts = new List<Contact>();

            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT id, first_name, last_name, phone, email, street, city, state, zip, country, 
                       notes, photo_path, birthday, company, created_date, modified_date 
                FROM contacts 
                ORDER BY last_name, first_name";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                contacts.Add(MapReaderToContact(reader));
            }

            // Load categories for each contact
            foreach (var contact in contacts)
            {
                contact.Categories = await GetContactCategoriesAsync(contact.Id);
            }

            return contacts;
        }

        /// <summary>
        /// Gets a contact by ID.
        /// </summary>
        public async Task<Contact?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT id, first_name, last_name, phone, email, street, city, state, zip, country, 
                       notes, photo_path, birthday, company, created_date, modified_date 
                FROM contacts 
                WHERE id = @id";
            command.Parameters.AddWithValue("id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var contact = MapReaderToContact(reader);
                await reader.CloseAsync();
                contact.Categories = await GetContactCategoriesAsync(contact.Id);
                return contact;
            }

            return null;
        }

        /// <summary>
        /// Adds a new contact to the database.
        /// </summary>
        public async Task<int> AddAsync(Contact contact)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO contacts (first_name, last_name, phone, email, street, city, state, zip, country, 
                                     notes, photo_path, birthday, company, created_date, modified_date)
                VALUES (@first_name, @last_name, @phone, @email, @street, @city, @state, @zip, @country, 
                        @notes, @photo_path, @birthday, @company, @created_date, @modified_date)
                RETURNING id";

            AddContactParameters(command, contact);
            contact.CreatedDate = DateTime.Now;
            contact.ModifiedDate = DateTime.Now;
            command.Parameters.AddWithValue("created_date", contact.CreatedDate);
            command.Parameters.AddWithValue("modified_date", contact.ModifiedDate);

            var id = Convert.ToInt32(await command.ExecuteScalarAsync());
            contact.Id = id;

            // Save categories
            await UpdateContactCategoriesAsync(id, contact.Categories);

            return id;
        }

        /// <summary>
        /// Updates an existing contact.
        /// </summary>
        public async Task<bool> UpdateAsync(Contact contact)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE contacts 
                SET first_name = @first_name, last_name = @last_name, phone = @phone, email = @email, 
                    street = @street, city = @city, state = @state, zip = @zip, country = @country, 
                    notes = @notes, photo_path = @photo_path, birthday = @birthday, company = @company, 
                    modified_date = @modified_date
                WHERE id = @id";

            AddContactParameters(command, contact);
            contact.ModifiedDate = DateTime.Now;
            command.Parameters.AddWithValue("modified_date", contact.ModifiedDate);
            command.Parameters.AddWithValue("id", contact.Id);

            var rowsAffected = await command.ExecuteNonQueryAsync();

            // Update categories
            await UpdateContactCategoriesAsync(contact.Id, contact.Categories);

            return rowsAffected > 0;
        }

        /// <summary>
        /// Deletes a contact by ID.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM contacts WHERE id = @id";
            command.Parameters.AddWithValue("id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        /// <summary>
        /// Searches contacts by name, email, phone, or company.
        /// </summary>
        public async Task<List<Contact>> SearchAsync(string searchTerm)
        {
            var contacts = new List<Contact>();

            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT id, first_name, last_name, phone, email, street, city, state, zip, country, 
                       notes, photo_path, birthday, company, created_date, modified_date 
                FROM contacts 
                WHERE LOWER(first_name) LIKE LOWER(@search) 
                   OR LOWER(last_name) LIKE LOWER(@search)
                   OR LOWER(email) LIKE LOWER(@search)
                   OR LOWER(phone) LIKE LOWER(@search)
                   OR LOWER(company) LIKE LOWER(@search)
                ORDER BY last_name, first_name";

            command.Parameters.AddWithValue("search", $"%{searchTerm}%");

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                contacts.Add(MapReaderToContact(reader));
            }

            // Load categories for each contact
            foreach (var contact in contacts)
            {
                contact.Categories = await GetContactCategoriesAsync(contact.Id);
            }

            return contacts;
        }

        /// <summary>
        /// Gets contacts by category ID.
        /// </summary>
        public async Task<List<Contact>> GetByCategoryAsync(int categoryId)
        {
            var contacts = new List<Contact>();

            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT c.id, c.first_name, c.last_name, c.phone, c.email, c.street, c.city, c.state, c.zip, c.country, 
                       c.notes, c.photo_path, c.birthday, c.company, c.created_date, c.modified_date 
                FROM contacts c
                INNER JOIN contact_categories cc ON c.id = cc.contact_id
                WHERE cc.category_id = @category_id
                ORDER BY c.last_name, c.first_name";

            command.Parameters.AddWithValue("category_id", categoryId);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                contacts.Add(MapReaderToContact(reader));
            }

            // Load categories for each contact
            foreach (var contact in contacts)
            {
                contact.Categories = await GetContactCategoriesAsync(contact.Id);
            }

            return contacts;
        }

        private Contact MapReaderToContact(NpgsqlDataReader reader)
        {
            return new Contact
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Phone = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                Street = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                City = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                State = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                Zip = reader.IsDBNull(8) ? string.Empty : reader.GetString(8),
                Country = reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                Notes = reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                PhotoPath = reader.IsDBNull(11) ? string.Empty : reader.GetString(11),
                Birthday = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                Company = reader.IsDBNull(13) ? string.Empty : reader.GetString(13),
                CreatedDate = reader.GetDateTime(14),
                ModifiedDate = reader.GetDateTime(15)
            };
        }

        private void AddContactParameters(NpgsqlCommand command, Contact contact)
        {
            command.Parameters.AddWithValue("first_name", contact.FirstName);
            command.Parameters.AddWithValue("last_name", contact.LastName);
            command.Parameters.AddWithValue("phone", (object?)contact.Phone ?? DBNull.Value);
            command.Parameters.AddWithValue("email", (object?)contact.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("street", (object?)contact.Street ?? DBNull.Value);
            command.Parameters.AddWithValue("city", (object?)contact.City ?? DBNull.Value);
            command.Parameters.AddWithValue("state", (object?)contact.State ?? DBNull.Value);
            command.Parameters.AddWithValue("zip", (object?)contact.Zip ?? DBNull.Value);
            command.Parameters.AddWithValue("country", (object?)contact.Country ?? DBNull.Value);
            command.Parameters.AddWithValue("notes", (object?)contact.Notes ?? DBNull.Value);
            command.Parameters.AddWithValue("photo_path", (object?)contact.PhotoPath ?? DBNull.Value);
            command.Parameters.AddWithValue("birthday", (object?)contact.Birthday ?? DBNull.Value);
            command.Parameters.AddWithValue("company", (object?)contact.Company ?? DBNull.Value);
        }

        private async Task<List<Category>> GetContactCategoriesAsync(int contactId)
        {
            var categories = new List<Category>();

            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT cat.id, cat.name, cat.color
                FROM categories cat
                INNER JOIN contact_categories cc ON cat.id = cc.category_id
                WHERE cc.contact_id = @contact_id";
            command.Parameters.AddWithValue("contact_id", contactId);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                categories.Add(new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Color = reader.GetString(2)
                });
            }

            return categories;
        }

        private async Task UpdateContactCategoriesAsync(int contactId, List<Category> categories)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            // Delete existing categories
            using var deleteCommand = connection.CreateCommand();
            deleteCommand.CommandText = "DELETE FROM contact_categories WHERE contact_id = @contact_id";
            deleteCommand.Parameters.AddWithValue("contact_id", contactId);
            await deleteCommand.ExecuteNonQueryAsync();

            // Insert new categories
            if (categories.Count > 0)
            {
                using var insertCommand = connection.CreateCommand();
                foreach (var category in categories)
                {
                    insertCommand.CommandText = "INSERT INTO contact_categories (contact_id, category_id) VALUES (@contact_id, @category_id)";
                    insertCommand.Parameters.Clear();
                    insertCommand.Parameters.AddWithValue("contact_id", contactId);
                    insertCommand.Parameters.AddWithValue("category_id", category.Id);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
