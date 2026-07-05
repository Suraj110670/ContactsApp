namespace ContactsApp.Models
{
    /// <summary>
    /// Represents a category/tag that can be assigned to contacts.
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = "#0078D4"; // Default to Windows blue
    }
}
