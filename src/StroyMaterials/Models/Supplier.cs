namespace StroyMaterials.Models;

public class Supplier
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
