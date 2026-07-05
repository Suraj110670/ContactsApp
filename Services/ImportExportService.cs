using ContactsApp.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ContactsApp.Services
{
    /// <summary>
    /// Service for importing and exporting contacts to/from CSV files.
    /// </summary>
    public class ImportExportService
    {
        /// <summary>
        /// Exports contacts to a CSV file.
        /// </summary>
        public async Task ExportToCsvAsync(List<Contact> contacts, string filePath)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true
                };

                using var writer = new StreamWriter(filePath);
                using var csv = new CsvWriter(writer, config);

                // Write headers
                csv.WriteField("FirstName");
                csv.WriteField("LastName");
                csv.WriteField("Phone");
                csv.WriteField("Email");
                csv.WriteField("Street");
                csv.WriteField("City");
                csv.WriteField("State");
                csv.WriteField("Zip");
                csv.WriteField("Country");
                csv.WriteField("Company");
                csv.WriteField("Birthday");
                csv.WriteField("Notes");
                csv.WriteField("Categories");
                await csv.NextRecordAsync();

                // Write data
                foreach (var contact in contacts)
                {
                    csv.WriteField(contact.FirstName);
                    csv.WriteField(contact.LastName);
                    csv.WriteField(contact.Phone);
                    csv.WriteField(contact.Email);
                    csv.WriteField(contact.Street);
                    csv.WriteField(contact.City);
                    csv.WriteField(contact.State);
                    csv.WriteField(contact.Zip);
                    csv.WriteField(contact.Country);
                    csv.WriteField(contact.Company);
                    csv.WriteField(contact.Birthday?.ToString("yyyy-MM-dd") ?? "");
                    csv.WriteField(contact.Notes);
                    csv.WriteField(string.Join("; ", contact.Categories.Select(c => c.Name)));
                    await csv.NextRecordAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to export contacts: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Imports contacts from a CSV file.
        /// </summary>
        public async Task<List<Contact>> ImportFromCsvAsync(string filePath)
        {
            var contacts = new List<Contact>();

            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    BadDataFound = null
                };

                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, config);

                await csv.ReadAsync();
                csv.ReadHeader();

                while (await csv.ReadAsync())
                {
                    var contact = new Contact
                    {
                        FirstName = csv.GetField("FirstName") ?? "",
                        LastName = csv.GetField("LastName") ?? "",
                        Phone = csv.GetField("Phone") ?? "",
                        Email = csv.GetField("Email") ?? "",
                        Street = csv.GetField("Street") ?? "",
                        City = csv.GetField("City") ?? "",
                        State = csv.GetField("State") ?? "",
                        Zip = csv.GetField("Zip") ?? "",
                        Country = csv.GetField("Country") ?? "",
                        Company = csv.GetField("Company") ?? "",
                        Notes = csv.GetField("Notes") ?? ""
                    };

                    // Parse birthday
                    var birthdayStr = csv.GetField("Birthday");
                    if (!string.IsNullOrWhiteSpace(birthdayStr) && DateTime.TryParse(birthdayStr, out var birthday))
                    {
                        contact.Birthday = birthday;
                    }

                    // Categories will need to be matched/created separately
                    var categoriesStr = csv.GetField("Categories");
                    if (!string.IsNullOrWhiteSpace(categoriesStr))
                    {
                        // Store category names in a temporary property for later processing
                        // This would need to be handled by the calling code to match against existing categories
                    }

                    contacts.Add(contact);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to import contacts: {ex.Message}", ex);
            }

            return contacts;
        }

        /// <summary>
        /// Validates the CSV file format before importing.
        /// </summary>
        public async Task<bool> ValidateCsvFormatAsync(string filePath)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                await csv.ReadAsync();
                csv.ReadHeader();

                var headers = csv.HeaderRecord;
                return headers != null && headers.Contains("FirstName") && headers.Contains("LastName");
            }
            catch
            {
                return false;
            }
        }
    }
}
