using Logistics.API.Data;
using Logistics.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TariffsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TariffsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/tariffs (Получить все тарифы)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tariff>>> GetTariffs()
        {
            return await _context.Tariffs.ToListAsync();
        }

        // POST: api/tariffs (Создать тариф)
        [HttpPost]
        public async Task<ActionResult<Tariff>> PostTariff(Tariff tariff)
        {
            _context.Tariffs.Add(tariff);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetTariffs", new { id = tariff.Id }, tariff);
        }

        // DELETE: api/tariffs/5 (Удалить тариф)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTariff(int id)
        {
            var tariff = await _context.Tariffs.FindAsync(id);
            if (tariff == null) return NotFound();

            _context.Tariffs.Remove(tariff);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}