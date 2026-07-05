using ContactsApp.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContactsApp.Data
{
    /// <summary>
    /// Repository for managing category data operations.
    /// </summary>
    public class CategoryRepository
    {
        private readonly DatabaseContext _context;

        public CategoryRepository(DatabaseContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all categories from the database.
        /// </summary>
        public async Task<List<Category>> GetAllAsync()
        {
            var categories = new List<Category>();

            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, name, color FROM categories ORDER BY name";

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

        /// <summary>
        /// Gets a category by ID.
        /// </summary>
        public async Task<Category?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, name, color FROM categories WHERE id = @id";
            command.Parameters.AddWithValue("id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Color = reader.GetString(2)
                };
            }

            return null;
        }

        /// <summary>
        /// Adds a new category to the database.
        /// </summary>
        public async Task<int> AddAsync(Category category)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO categories (name, color)
                VALUES (@name, @color)
                RETURNING id";

            command.Parameters.AddWithValue("name", category.Name);
            command.Parameters.AddWithValue("color", category.Color);

            var id = Convert.ToInt32(await command.ExecuteScalarAsync());
            category.Id = id;

            return id;
        }

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        public async Task<bool> UpdateAsync(Category category)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE categories 
                SET name = @name, color = @color
                WHERE id = @id";

            command.Parameters.AddWithValue("name", category.Name);
            command.Parameters.AddWithValue("color", category.Color);
            command.Parameters.AddWithValue("id", category.Id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        /// <summary>
        /// Deletes a category by ID.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM categories WHERE id = @id";
            command.Parameters.AddWithValue("id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        /// <summary>
        /// Gets the count of contacts associated with a category.
        /// </summary>
        public async Task<int> GetContactCountAsync(int categoryId)
        {
            using var connection = _context.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM contact_categories WHERE category_id = @category_id";
            command.Parameters.AddWithValue("category_id", categoryId);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count;
        }
    }
}
