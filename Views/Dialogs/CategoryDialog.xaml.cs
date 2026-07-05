using ContactsApp.Models;
using ContactsApp.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;

namespace ContactsApp.Views.Dialogs
{
    public sealed partial class CategoryDialog : ContentDialog
    {
        private readonly DatabaseService _databaseService;

        public ObservableCollection<Category> Categories { get; }

        public CategoryDialog()
        {
            InitializeComponent();
            _databaseService = DatabaseService.Instance;
            Categories = new ObservableCollection<Category>();

            LoadCategories();
        }

        private async void LoadCategories()
        {
            try
            {
                var categories = await _databaseService.Categories.GetAllAsync();
                Categories.Clear();
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Failed to load categories: {ex.Message}";
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var name = CategoryNameTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                StatusTextBlock.Text = "Please enter a category name.";
                return;
            }

            try
            {
                var color = CategoryColorPicker.Color;
                var hexColor = $"#{color.R:X2}{color.G:X2}{color.B:X2}";

                var category = new Category
                {
                    Name = name,
                    Color = hexColor
                };

                await _databaseService.Categories.AddAsync(category);
                Categories.Add(category);

                CategoryNameTextBox.Text = string.Empty;
                StatusTextBlock.Text = string.Empty;
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Failed to add category: {ex.Message}";
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int categoryId)
            {
                try
                {
                    // Check if category is in use
                    var count = await _databaseService.Categories.GetContactCountAsync(categoryId);
                    if (count > 0)
                    {
                        StatusTextBlock.Text = $"Cannot delete category: {count} contact(s) are using it.";
                        return;
                    }

                    await _databaseService.Categories.DeleteAsync(categoryId);

                    // Remove from ObservableCollection
                    for (int i = 0; i < Categories.Count; i++)
                    {
                        if (Categories[i].Id == categoryId)
                        {
                            Categories.RemoveAt(i);
                            break;
                        }
                    }

                    StatusTextBlock.Text = string.Empty;
                }
                catch (Exception ex)
                {
                    StatusTextBlock.Text = $"Failed to delete category: {ex.Message}";
                }
            }
        }
    }
}
