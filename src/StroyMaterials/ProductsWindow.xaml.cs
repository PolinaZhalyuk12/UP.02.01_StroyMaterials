using System.Windows;
using System.Windows.Controls;
using StroyMaterials.Data;
using StroyMaterials.Helpers;
using StroyMaterials.Models;
using Microsoft.EntityFrameworkCore;

namespace StroyMaterials;

public partial class ProductsWindow : Window
{
    private List<Product> allProducts;

    // чтобы нельзя было открыть сразу несколько окон редактирования
    private bool editWindowOpened = false;

    public ProductsWindow()
    {
        InitializeComponent();

        UserNameText.Text = Session.UserName;

        SortBox.ItemsSource = new List<string>
        {
            "Без сортировки",
            "Количество: по возрастанию",
            "Количество: по убыванию",
            "Цена: по возрастанию",
            "Цена: по убыванию",
            "Скидка: по возрастанию",
            "Скидка: по убыванию"
        };
        SortBox.SelectedIndex = 0;

        LoadManufacturers();

        // гость и клиент видят только список
        if (!Session.CanSearch)
        {
            ToolsPanel.Visibility = Visibility.Collapsed;
        }
        OrdersButton.Visibility = Session.CanSearch ? Visibility.Visible : Visibility.Collapsed;
        AddButton.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

        LoadProducts();
    }

    // Первым пунктом в списке идёт "Все производители" - он сбрасывает фильтр
    private void LoadManufacturers()
    {
        var manufacturers = new List<string> { "Все производители" };
        try
        {
            using var db = new StroyMaterialsContext();
            manufacturers.AddRange(db.Manufacturers.OrderBy(m => m.ManufacturerName).Select(m => m.ManufacturerName));
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось загрузить список производителей.\n\n" + ex.Message);
        }
        FilterBox.ItemsSource = manufacturers;
        FilterBox.SelectedIndex = 0;
    }

    private void LoadProducts()
    {
        try
        {
            using var db = new StroyMaterialsContext();
            allProducts = db.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .AsNoTracking()
                .OrderBy(p => p.ProductId)
                .ToList();
        }
        catch (Exception ex)
        {
            allProducts = new List<Product>();
            MessageHelper.ShowError("Не удалось загрузить товары из базы данных.\n\n" + ex.Message);
        }

        UpdateList();
    }

    // Поиск, фильтр и сортировка работают вместе, каждый раз пересчитываем список целиком
    private void UpdateList()
    {
        if (allProducts == null)
        {
            return;
        }

        IEnumerable<Product> result = allProducts;

        if (Session.CanSearch)
        {
            string text = SearchBox.Text.Trim().ToLower();
            if (text != "")
            {
                result = result.Where(p =>
                    p.Article.ToLower().Contains(text) ||
                    p.ProductName.ToLower().Contains(text) ||
                    p.Category.CategoryName.ToLower().Contains(text) ||
                    (p.Description ?? "").ToLower().Contains(text) ||
                    p.Manufacturer.ManufacturerName.ToLower().Contains(text) ||
                    p.Supplier.SupplierName.ToLower().Contains(text) ||
                    p.Unit.UnitName.ToLower().Contains(text));
            }

            if (FilterBox.SelectedIndex > 0)
            {
                string manufacturerName = FilterBox.SelectedItem.ToString();
                result = result.Where(p => p.Manufacturer.ManufacturerName == manufacturerName);
            }

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.Stock);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.Stock);
                    break;
                case 3:
                    result = result.OrderBy(p => p.Price);
                    break;
                case 4:
                    result = result.OrderByDescending(p => p.Price);
                    break;
                case 5:
                    result = result.OrderBy(p => p.Discount);
                    break;
                case 6:
                    result = result.OrderByDescending(p => p.Discount);
                    break;
            }
        }

        var list = result.ToList();
        ProductsList.ItemsSource = list;
        CountText.Text = "Показано товаров: " + list.Count + " из " + allProducts.Count;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateList();
    }

    private void Options_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateList();
    }

    // Открыть окно добавления/редактирования. productId == null - добавление
    private void OpenEditWindow(int? productId)
    {
        if (editWindowOpened)
        {
            MessageHelper.ShowWarning("Окно редактирования уже открыто. Закройте его, прежде чем открывать новое.");
            return;
        }

        editWindowOpened = true;
        var editWindow = new ProductEditWindow(productId);
        editWindow.Owner = this;
        bool? saved = editWindow.ShowDialog();
        editWindowOpened = false;

        if (saved == true)
        {
            LoadProducts();
        }
    }

    private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var product = ProductsList.SelectedItem as Product;
        if (product == null)
        {
            return;
        }

        // редактировать может только администратор
        if (Session.IsAdmin)
        {
            ProductsList.SelectedItem = null;
            OpenEditWindow(product.ProductId);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        OpenEditWindow(null);
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        int productId = (int)((Button)sender).Tag;

        try
        {
            using var db = new StroyMaterialsContext();
            var product = db.Products.Find(productId);
            if (product == null)
            {
                MessageHelper.ShowError("Товар уже удалён. Список будет обновлён.");
                LoadProducts();
                return;
            }

            // товар из заказа удалять нельзя
            if (db.OrderItems.Any(i => i.ProductId == productId))
            {
                MessageHelper.ShowWarning("Товар «" + product.ProductName + "» присутствует в заказах, поэтому его нельзя удалить. " +
                                          "Сначала удалите его из заказов.");
                return;
            }

            if (!MessageHelper.Confirm("Удалить товар «" + product.ProductName + "»? Это действие нельзя отменить."))
            {
                return;
            }

            string photo = product.Photo;
            db.Products.Remove(product);
            db.SaveChanges();
            ImageHelper.DeletePhoto(photo);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось удалить товар.\n\n" + ex.Message);
        }

        LoadProducts();
    }

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        var ordersWindow = new OrdersWindow();
        ordersWindow.Owner = this;
        ordersWindow.ShowDialog();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }
}
