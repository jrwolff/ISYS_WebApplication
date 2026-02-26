using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppAssignment;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CLASSController : ControllerBase
    {
        private readonly WebApplication1Context _context;

        public CLASSController(WebApplication1Context context)
        {
            _context = context;
        }

        // GET: api/CLASS
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CLASS>>> GetCLASS()
        {
            return await _context.CLASS.ToListAsync();
        }

        // GET: api/CLASS/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CLASS>> GetCLASS(string id)
        {
            var cLASS = await _context.CLASS.FindAsync(id);

            if (cLASS == null)
            {
                return NotFound();
            }

            return cLASS;
        }

        // PUT: api/CLASS/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCLASS(string id, CLASS cLASS)
        {
            if (id != cLASS.CLASS_ID)
            {
                return BadRequest();
            }

            _context.Entry(cLASS).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CLASSExists(id))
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

        // POST: api/CLASS
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CLASS>> PostCLASS(CLASS cLASS)
        {
            _context.CLASS.Add(cLASS);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (CLASSExists(cLASS.CLASS_ID))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetCLASS", new { id = cLASS.CLASS_ID }, cLASS);
        }

        // DELETE: api/CLASS/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCLASS(string id)
        {
            var cLASS = await _context.CLASS.FindAsync(id);
            if (cLASS == null)
            {
                return NotFound();
            }

            _context.CLASS.Remove(cLASS);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CLASSExists(string id)
        {
            return _context.CLASS.Any(e => e.CLASS_ID == id);
        }
    }
}
