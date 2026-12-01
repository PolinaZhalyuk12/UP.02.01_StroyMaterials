namespace StroyMaterials.Models;

public class User
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    public virtual Role Role { get; set; }
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
