using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using sixdemo.Context;
using sixdemo.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sixdemo.Views
{
    public partial class ClientWindow : Window
    {
        //Название имя пользака
        public ClientWindow(string? fullName)
        {
            InitializeComponent();
            UserNameText.Text = fullName;
            LoadProducts();
        }
        // Список ккоторый обновляется
        private List<Product> allproducts = new List<Product>();
        public ClientWindow()
        {
            InitializeComponent();
            LoadProducts();
        }
        //Подсоединение ID => название
        private async Task LoadProducts()
        {
            using var db = new SixdemoContext();

            allproducts = await db.Products
                .Include(x => x.CreatorNavigation)
                .Include(x => x.ManufactureNavigation)
                .Include(x => x.AboutNavigation)
                .Include(x => x.SplitCategoryNavigation)
                .ThenInclude(x => x.CategoryNavigation)
                .ToListAsync();
            ProducsBox.ItemsSource = allproducts;
        }
        //Сорт поиск филтр
        private void Filter()
        {
            string search = SearchText.Text?.Trim() ?? "";

            var result = allproducts
                .Where(x => x.ProductsName.Contains(search) || x.AboutNavigation.AboutName.Contains(search))
                .ToList();

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(x => x.ProductsName).ToList();
                    break;
                case 2:
                    result = result.OrderByDescending(x => x.ProductsName).ToList();
                    break;

            }

            if (CategoryBox.SelectedIndex > 0) 
            {
                string categotey = (CategoryBox.SelectedItem as ComboBoxItem).Content.ToString();

                result = result
                    .Where(x => x.SplitCategoryNavigation.CategoryNavigation.CategoryName == categotey)
                    .ToList();
                
            
            }

            ProducsBox.SelectedItem = result.ToList();
        }
        private void SearchBox(object? sender, TextChangingEventArgs e)
        {
            Filter();

        }

        private void Sort_Select(object? sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void Category_Select(object? sender, SelectionChangedEventArgs e)
        {
            Filter();
        }
        //Кнопка назад
        private void CencelButton(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var window = new MainWindow();
            window.Show();
            this.Hide();
        }
    }
}
