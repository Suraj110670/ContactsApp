namespace ContactsApp.Models
{
    /// <summary>
    /// Junction table entity for many-to-many relationship between Contacts and Categories.
    /// </summary>
    public class ContactCategory
    {
        public int ContactId { get; set; }
        public int CategoryId { get; set; }
    }
}
