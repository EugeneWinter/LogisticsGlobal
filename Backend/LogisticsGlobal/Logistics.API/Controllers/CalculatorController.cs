using Logistics.API.Data;
using Logistics.API.DTOs;
using Logistics.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculatorController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly MapService _mapService;

        public CalculatorController(AppDbContext context, MapService mapService)
        {
            _context = context;
            _mapService = mapService;
        }

        [HttpPost("calculate")]
        public async Task<ActionResult<CalculateResponse>> Calculate(CalculateRequest request)
        {
            var tariff = await _context.Tariffs.FindAsync(request.TariffId);
            if (tariff == null) return BadRequest("Тариф не найден");

            double? distance = await _mapService.CalculateDistanceAsync(request.FromCity, request.ToCity);

            if (distance == null)
            {
                return BadRequest("Один из городов не найден! Проверьте написание (латиницей).");
            }

            // Считаем цену: (ЦенаКм * Км) + (ЦенаКг * Кг)
            decimal price = (tariff.PricePerKm * (decimal)distance.Value) +
                            (tariff.PricePerKg * (decimal)request.WeightKg);

            return new CalculateResponse
            {
                DistanceKm = distance.Value,
                TotalPrice = Math.Round(price, 2),
                Currency = "RUB"
            };
        }
    }
}