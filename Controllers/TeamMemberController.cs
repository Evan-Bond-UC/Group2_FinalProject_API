using Group2_FinalProject_API.Data;
using Group2_FinalProject_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Group2_FinalProject_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamMemberController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeamMemberController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                var firstFive = await _context.Members.Take(5).ToListAsync();
                return Ok(firstFive);
            }

            var teamMember = await _context.Members.FindAsync(id);
            if (teamMember == null)
            {
                return NotFound();
            }

            return Ok(teamMember);
        }

        [HttpPost]
        public async Task<ActionResult<TeamMember>> Post(TeamMember teamMember)
        {
            _context.Members.Add(teamMember);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = teamMember.Id }, teamMember);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, TeamMember teamMember)
        {
            if (id != teamMember.Id)
            {
                return BadRequest();
            }

            _context.Entry(teamMember).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Members.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var teamMember = await _context.Members.FindAsync(id);
            if (teamMember == null)
            {
                return NotFound(); }

            _context.Members.Remove(teamMember);
            await _context.SaveChangesAsync();

            return NoContent(); }
    }
}