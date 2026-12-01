namespace StroyMaterials.Models;

public class Unit
{
    public int UnitId { get; set; }
    public string UnitName { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
