using System.Globalization;
using System.Windows;
using StroyMaterials.Data;
using StroyMaterials.Helpers;
using StroyMaterials.Models;
using Microsoft.Win32;

namespace StroyMaterials;

public partial class ProductEditWindow : Window
{
    private readonly int? productId;
    private string currentPhoto;      // путь к фото, который сейчас лежит в базе
    private string selectedPhotoFile; // файл, который администратор выбрал, но ещё не сохранил

    private readonly CultureInfo russian = new CultureInfo("ru-RU");

    public ProductEditWindow(int? productId)
    {
        InitializeComponent();
        this.productId = productId;

        LoadLists();

        if (productId == null)
        {
            HeaderText.Text = "Добавление товара";
            // ID при добавлении не показываем
            IdLabel.Visibility = Visibility.Collapsed;
            IdBox.Visibility = Visibility.Collapsed;
            PriceBox.Text = "0";
            StockBox.Text = "0";
            DiscountBox.Text = "0";
            PhotoImage.Source = ImageHelper.LoadImage(null);
        }
        else
        {
            HeaderText.Text = "Редактирование товара";
            LoadProduct(productId.Value);
        }
    }

    private void LoadLists()
    {
        using var db = new StroyMaterialsContext();
        CategoryBox.ItemsSource = db.Categories.OrderBy(c => c.CategoryName).ToList();
        SupplierBox.ItemsSource = db.Suppliers.OrderBy(s => s.SupplierName).Select(s => s.SupplierName).ToList();
        ManufacturerBox.ItemsSource = db.Manufacturers.OrderBy(m => m.ManufacturerName).ToList();
        UnitBox.ItemsSource = db.Units.OrderBy(u => u.UnitName).Select(u => u.UnitName).ToList();
    }

    private void LoadProduct(int id)
    {
        using var db = new StroyMaterialsContext();
        var product = db.Products.Find(id);
        if (product == null)
        {
            MessageHelper.ShowError("Этот товар уже удалён из базы данных. Список товаров будет обновлён.");
            // DialogResult нельзя ставить в конструкторе, поэтому закрываем окно после загрузки
            Loaded += (s, e) => DialogResult = true;
            return;
        }

        IdBox.Text = product.ProductId.ToString();
        ArticleBox.Text = product.Article;
        NameBox.Text = product.ProductName;
        CategoryBox.SelectedValue = product.CategoryId;
        DescriptionBox.Text = product.Description;
        PriceBox.Text = product.Price.ToString("0.00", russian);
        StockBox.Text = product.Stock.ToString();
        DiscountBox.Text = product.Discount.ToString("0.##", russian);

        ManufacturerBox.SelectedValue = product.ManufacturerId;
        SupplierBox.Text = db.Suppliers.Find(product.SupplierId).SupplierName;
        UnitBox.Text = db.Units.Find(product.UnitId).UnitName;

        currentPhoto = product.Photo;
        PhotoImage.Source = ImageHelper.LoadImage(currentPhoto);
    }

    private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog();
        dialog.Title = "Выберите фото товара";
        dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            // показываем выбранную картинку, а сохраним её только при нажатии "Сохранить"
            var preview = new System.Windows.Media.Imaging.BitmapImage();
            preview.BeginInit();
            preview.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
            preview.UriSource = new Uri(dialog.FileName);
            preview.EndInit();

            PhotoImage.Source = preview;
            selectedPhotoFile = dialog.FileName;
        }
        catch (Exception)
        {
            MessageHelper.ShowError("Не удалось открыть выбранный файл. Убедитесь, что это изображение в формате JPG, PNG или BMP.");
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // собираем все ошибки сразу, чтобы пользователь исправил их за один раз
        var errors = new List<string>();

        string article = ArticleBox.Text.Trim();
        string name = NameBox.Text.Trim();
        string supplierName = SupplierBox.Text.Trim();
        string unitName = UnitBox.Text.Trim();

        if (article == "")
        {
            errors.Add("Введите артикул.");
        }
        if (name == "")
        {
            errors.Add("Введите наименование товара.");
        }
        if (CategoryBox.SelectedValue == null)
        {
            errors.Add("Выберите категорию из списка.");
        }
        if (ManufacturerBox.SelectedValue == null)
        {
            errors.Add("Выберите производителя из списка.");
        }
        if (supplierName == "")
        {
            errors.Add("Укажите поставщика.");
        }
        if (unitName == "")
        {
            errors.Add("Укажите единицу измерения.");
        }

        // допускаем и запятую, и точку как разделитель
        decimal price = 0;
        if (!decimal.TryParse(PriceBox.Text.Trim().Replace('.', ','), NumberStyles.Number, russian, out price) || price < 0)
        {
            errors.Add("Цена должна быть числом не меньше 0 (например, 1999,90).");
        }
        else if (Math.Round(price, 2) != price)
        {
            errors.Add("В цене может быть не больше двух знаков после запятой.");
        }

        int stock = 0;
        if (!int.TryParse(StockBox.Text.Trim(), out stock) || stock < 0)
        {
            errors.Add("Количество на складе должно быть целым числом не меньше 0.");
        }

        decimal discount = 0;
        if (!decimal.TryParse(DiscountBox.Text.Trim().Replace('.', ','), NumberStyles.Number, russian, out discount)
            || discount < 0 || discount > 100)
        {
            errors.Add("Скидка должна быть числом от 0 до 100.");
        }

        if (errors.Count > 0)
        {
            MessageHelper.ShowError("Данные не сохранены. Исправьте ошибки:\n\n• " + string.Join("\n• ", errors));
            return;
        }

        try
        {
            using var db = new StroyMaterialsContext();

            // артикул должен быть уникальным
            bool articleExists = db.Products.Any(p => p.Article == article && p.ProductId != (productId ?? 0));
            if (articleExists)
            {
                MessageHelper.ShowError("Товар с артикулом «" + article + "» уже есть в базе. Введите другой артикул.");
                return;
            }

            Product product;
            if (productId == null)
            {
                product = new Product();
                db.Products.Add(product);
            }
            else
            {
                product = db.Products.Find(productId.Value);
                if (product == null)
                {
                    MessageHelper.ShowError("Редактируемый товар был удалён. Закройте окно и обновите список.");
                    return;
                }
            }

            product.Article = article;
            product.ProductName = name;
            product.CategoryId = (int)CategoryBox.SelectedValue;
            product.Description = DescriptionBox.Text.Trim();
            product.SupplierId = GetSupplierId(db, supplierName);
            product.Price = price;
            product.Stock = stock;
            product.Discount = discount;
            product.ManufacturerId = (int)ManufacturerBox.SelectedValue;
            product.UnitId = GetUnitId(db, unitName);

            string oldPhoto = product.Photo;
            if (selectedPhotoFile != null)
            {
                product.Photo = ImageHelper.SaveProductPhoto(selectedPhotoFile);
            }

            db.SaveChanges();

            // старое фото удаляем только после успешного сохранения
            if (selectedPhotoFile != null)
            {
                ImageHelper.DeletePhoto(oldPhoto);
            }

            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось сохранить товар. Проверьте подключение к базе данных и повторите попытку.\n\n" + ex.Message);
        }
    }

    // Если поставщика ещё нет в справочнике - добавляем
    private int GetSupplierId(StroyMaterialsContext db, string name)
    {
        var supplier = db.Suppliers.FirstOrDefault(s => s.SupplierName == name);
        if (supplier == null)
        {
            supplier = new Supplier { SupplierName = name };
            db.Suppliers.Add(supplier);
            db.SaveChanges();
        }
        return supplier.SupplierId;
    }

    private int GetUnitId(StroyMaterialsContext db, string name)
    {
        var unit = db.Units.FirstOrDefault(u => u.UnitName == name);
        if (unit == null)
        {
            unit = new Unit { UnitName = name };
            db.Units.Add(unit);
            db.SaveChanges();
        }
        return unit.UnitId;
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
