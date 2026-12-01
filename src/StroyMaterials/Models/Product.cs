using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using StroyMaterials.Helpers;

namespace StroyMaterials.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Article { get; set; }
    public string ProductName { get; set; }
    public int UnitId { get; set; }
    public decimal Price { get; set; }
    public int SupplierId { get; set; }
    public int ManufacturerId { get; set; }
    public int CategoryId { get; set; }
    public decimal Discount { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; }
    public string Photo { get; set; }

    public virtual Unit Unit { get; set; }
    public virtual Supplier Supplier { get; set; }
    public virtual Manufacturer Manufacturer { get; set; }
    public virtual Category Category { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // ---- поля только для отображения в списке товаров ----

    [NotMapped]
    public string Title => Category.CategoryName + " | " + ProductName;

    [NotMapped]
    public string DescriptionText => "Описание товара: " + Description;

    [NotMapped]
    public string ManufacturerText => "Производитель: " + Manufacturer.ManufacturerName;

    [NotMapped]
    public string SupplierText => "Поставщик: " + Supplier.SupplierName;

    [NotMapped]
    public string UnitText => "Единица измерения: " + Unit.UnitName;

    [NotMapped]
    public string StockText => "Количество на складе: " + Stock;

    [NotMapped]
    public decimal FinalPrice => Math.Round(Price * (100 - Discount) / 100, 2);

    [NotMapped]
    public string OldPriceText => Price.ToString("N2") + " руб.";

    [NotMapped]
    public string FinalPriceText => FinalPrice.ToString("N2") + " руб.";

    // старая цена показывается (и зачёркивается) только если есть скидка
    [NotMapped]
    public Visibility OldPriceVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

    [NotMapped]
    public string DiscountText => Discount.ToString("0.##") + "%";

    [NotMapped]
    public Visibility DeleteVisibility => Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

    [NotMapped]
    public BitmapImage PhotoImage => ImageHelper.LoadImage(Photo);

    // нет на складе - голубой, скидка больше 12% - #F4A460, иначе белый
    [NotMapped]
    public Brush RowBackground
    {
        get
        {
            if (Stock <= 0)
            {
                return Brushes.LightBlue;
            }
            if (Discount > 12)
            {
                return (Brush)new BrushConverter().ConvertFrom("#F4A460");
            }
            return Brushes.White;
        }
    }
}
