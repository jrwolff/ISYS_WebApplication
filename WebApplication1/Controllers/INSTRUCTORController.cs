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
    public class INSTRUCTORController : ControllerBase
    {
        private readonly WebApplication1Context _context;

        public INSTRUCTORController(WebApplication1Context context)
        {
            _context = context;
        }

        // GET: api/INSTRUCTOR
        [HttpGet]
        public async Task<ActionResult<IEnumerable<INSTRUCTOR>>> GetINSTRUCTOR()
        {
            return await _context.INSTRUCTOR.ToListAsync();
        }

        // GET: api/INSTRUCTOR/5
        [HttpGet("{id}")]
        public async Task<ActionResult<INSTRUCTOR>> GetINSTRUCTOR(int id)
        {
            var iNSTRUCTOR = await _context.INSTRUCTOR.FindAsync(id);

            if (iNSTRUCTOR == null)
            {
                return NotFound();
            }

            return iNSTRUCTOR;
        }

        // PUT: api/INSTRUCTOR/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutINSTRUCTOR(int id, INSTRUCTOR iNSTRUCTOR)
        {
            if (id != iNSTRUCTOR.INST_ID)
            {
                return BadRequest();
            }

            _context.Entry(iNSTRUCTOR).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!INSTRUCTORExists(id))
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

        // POST: api/INSTRUCTOR
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<INSTRUCTOR>> PostINSTRUCTOR(INSTRUCTOR iNSTRUCTOR)
        {
            _context.INSTRUCTOR.Add(iNSTRUCTOR);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetINSTRUCTOR", new { id = iNSTRUCTOR.INST_ID }, iNSTRUCTOR);
        }

        // DELETE: api/INSTRUCTOR/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteINSTRUCTOR(int id)
        {
            var iNSTRUCTOR = await _context.INSTRUCTOR.FindAsync(id);
            if (iNSTRUCTOR == null)
            {
                return NotFound();
            }

            _context.INSTRUCTOR.Remove(iNSTRUCTOR);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool INSTRUCTORExists(int id)
        {
            return _context.INSTRUCTOR.Any(e => e.INST_ID == id);
        }
    }
}
