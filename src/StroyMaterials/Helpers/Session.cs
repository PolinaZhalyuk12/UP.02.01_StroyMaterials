using StroyMaterials.Models;

namespace StroyMaterials.Helpers;

// Хранит того, кто сейчас вошёл в систему
public static class Session
{
    public const string AdminRole = "Администратор";
    public const string ManagerRole = "Менеджер";
    public const string ClientRole = "Авторизированный клиент";

    // null - значит гость
    public static User CurrentUser { get; set; }

    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role.RoleName == AdminRole;

    public static bool IsManager => CurrentUser != null && CurrentUser.Role.RoleName == ManagerRole;

    // поиск, фильтр и сортировка доступны менеджеру и администратору
    public static bool CanSearch => IsAdmin || IsManager;

    public static string UserName => CurrentUser == null ? "Гость" : CurrentUser.FullName;
}
