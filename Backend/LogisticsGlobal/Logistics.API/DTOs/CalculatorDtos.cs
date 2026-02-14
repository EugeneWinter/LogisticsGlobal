namespace Logistics.API.DTOs
{
    public class CalculateRequest
    {
        public string FromCity { get; set; } = string.Empty;
        public string ToCity { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public int TariffId { get; set; }
    }

    public class CalculateResponse
    {
        public double DistanceKm { get; set; }
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = "RUB";
    }
}