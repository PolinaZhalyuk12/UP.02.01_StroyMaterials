using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterials.Models;

public class Order
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    public int PickupPointId { get; set; }
    public int UserId { get; set; }
    public int ReceiveCode { get; set; }
    public int StatusId { get; set; }

    public virtual PickupPoint PickupPoint { get; set; }
    public virtual User User { get; set; }
    public virtual OrderStatus Status { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // ---- поля только для отображения в списке заказов ----

    // "Артикул заказа" в том же виде, как в исходном файле: артикул, количество, артикул, количество
    [NotMapped]
    public string ArticleText
    {
        get
        {
            var parts = OrderItems.Select(i => i.Product.Article + ", " + i.Quantity);
            return string.Join(", ", parts);
        }
    }

    [NotMapped]
    public string StatusText => "Статус заказа: " + Status.StatusName;

    [NotMapped]
    public string AddressText => "Адрес пункта выдачи: " + PickupPoint.Address;

    [NotMapped]
    public string OrderDateText => "Дата заказа: " + OrderDate.ToString("dd.MM.yyyy");

    [NotMapped]
    public string DeliveryDateText => DeliveryDate.ToString("dd.MM.yyyy");
}
