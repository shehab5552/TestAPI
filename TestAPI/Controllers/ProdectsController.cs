using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestAPI.Data;
using TestAPI.Models;

namespace TestAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProdectsController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public ProdectsController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<prodect>>> GetProdects()
        {
            return await _context.Prodects.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<prodect>> GetProdect(int id)
        {
            var item = await _context.Prodects.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<prodect>> PostProdect(prodect item)
        {
            _context.Prodects.Add(item);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProdect), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProdect(int id, prodect item)
        {
            if (id != item.Id)
            {
                return BadRequest();
            }

            _context.Entry(item).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProdect(int id)
        {
            var item = await _context.Prodects.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.Prodects.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}