using System.ComponentModel.DataAnnotations.Schema;

namespace Logistics.API.Models
{
    public enum OrderStatus
    {
        New = 0,
        InProcess = 1,
        Completed = 2,
        Canceled = 3
    }

    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public string Description { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
        public string ReceiverAddress { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public double DistanceKm { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.New;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}