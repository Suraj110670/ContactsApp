using System;
using System.Collections.Generic;

namespace ContactsApp.Models
{
    /// <summary>
    /// Represents a contact with extended information including personal details,
    /// contact information, address, and metadata.
    /// </summary>
    public class Contact
    {
        public int Id { get; set; }

        // Name
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Contact Information
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Address
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        // Additional Information
        public string Notes { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; }
        public string Company { get; set; } = string.Empty;

        // Metadata
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        public List<Category> Categories { get; set; } = new List<Category>();

        // Computed properties
        public string FullName => $"{FirstName} {LastName}".Trim();

        public string DisplayAddress
        {
            get
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(Street)) parts.Add(Street);
                if (!string.IsNullOrWhiteSpace(City)) parts.Add(City);
                if (!string.IsNullOrWhiteSpace(State)) parts.Add(State);
                if (!string.IsNullOrWhiteSpace(Zip)) parts.Add(Zip);
                if (!string.IsNullOrWhiteSpace(Country)) parts.Add(Country);
                return string.Join(", ", parts);
            }
        }
    }
}
