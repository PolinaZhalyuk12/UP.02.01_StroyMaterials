namespace StroyMaterials.Models;

public class OrderStatus
{
    public int StatusId { get; set; }
    public string StatusName { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
