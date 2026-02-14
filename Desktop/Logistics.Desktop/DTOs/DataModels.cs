using System;

namespace Logistics.Desktop.DTOs
{
    public class TariffDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal PricePerKm { get; set; }
        public decimal PricePerKg { get; set; }
    }
    public class OrderDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string ReceiverAddress { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public double DistanceKm { get; set; }
        public decimal TotalPrice { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public UserDto? User { get; set; }

        public string StatusName
        {
            get
            {
                return Status switch
                {
                    0 => "Новый",
                    1 => "В пути",
                    2 => "Доставлен",
                    3 => "Отменен",
                    _ => "Неизвестно"
                };
            }
        }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;

        public int Role { get; set; }
        public string RoleName => Role == 1 ? "Администратор" : "Клиент";
    }
}