namespace Logistics.API.Models
{
    public enum UserRole
    {
        Client = 0,
        Admin = 1
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty; // Логин
        public string PasswordHash { get; set; } = string.Empty; // Хеш пароля
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }
}