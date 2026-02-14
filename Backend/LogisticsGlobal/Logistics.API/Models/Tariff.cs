using System.ComponentModel.DataAnnotations.Schema;

namespace Logistics.API.Models
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Название тарифа

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerKm { get; set; } // Цена за км

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerKg { get; set; } // Цена за кг
    }
}