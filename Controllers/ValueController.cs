using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestInfotecs;
using TestInfotecs.Models;

namespace testInfotecs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValueController : ControllerBase
    {
        private readonly TestInfotecsDbContext _context;

        public ValueController(TestInfotecsDbContext context)
        {
            _context = context;
        }

        // GET: api/Value
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Values>>> GetValues()
        {
            return await _context.Values.ToListAsync();
        }

        // GET: api/Value/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Values>> GetValues(string id)
        {
            var values = await _context.Values.FindAsync(id);

            if (values == null)
            {
                return NotFound();
            }

            return values;
        }

        // PUT: api/Value/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutValues(string id, Values values)
        {
            if (id != values.FileName)
            {
                return BadRequest();
            }

            _context.Entry(values).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ValuesExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Value
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Values>> PostValues(Values values)
        {
            _context.Values.Add(values);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (ValuesExists(values.FileName))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetValues", new { id = values.FileName }, values);
        }

        // DELETE: api/Value/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteValues(string id)
        {
            var values = await _context.Values.FindAsync(id);
            if (values == null)
            {
                return NotFound();
            }

            _context.Values.Remove(values);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ValuesExists(string id)
        {
            return _context.Values.Any(e => e.FileName == id);
        }
    }
}
