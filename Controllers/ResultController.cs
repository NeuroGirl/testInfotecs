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
    public class ResultController : ControllerBase
    {
        private readonly TestInfotecsDbContext _context;

        public ResultController(TestInfotecsDbContext context)
        {
            _context = context;
        }

        // GET: api/Result
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TestInfotecs.Models.Results>>> GetResults()
        {
            return await _context.Results.ToListAsync();
        }

        // GET: api/Result/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TestInfotecs.Models.Results>> GetResults(string id)
        {
            var results = await _context.Results.FindAsync(id);

            if (results == null)
            {
                return NotFound();
            }

            return results;
        }

        // PUT: api/Result/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResults(string id, TestInfotecs.Models.Results results)
        {
            if (id != results.FileName)
            {
                return BadRequest();
            }

            _context.Entry(results).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResultsExists(id))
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

        // POST: api/Result
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TestInfotecs.Models.Results>> PostResults(TestInfotecs.Models.Results results)
        {
            _context.Results.Add(results);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (ResultsExists(results.FileName))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetResults", new { id = results.FileName }, results);
        }

        // DELETE: api/Result/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResults(string id)
        {
            var results = await _context.Results.FindAsync(id);
            if (results == null)
            {
                return NotFound();
            }

            _context.Results.Remove(results);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ResultsExists(string id)
        {
            return _context.Results.Any(e => e.FileName == id);
        }
    }
}
