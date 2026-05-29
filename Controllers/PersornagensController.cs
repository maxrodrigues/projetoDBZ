using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoDBZ.Data;
using ProjetoDBZ.Models;

namespace ProjetoDBZ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersornagensController : ControllerBase
    {
        private AppDbContext _appDbContext;

        public PersornagensController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagens () => Ok (await _appDbContext.DBZ.ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Personagem>> GetPersonagem (int id)
        {
            var personagem = await _appDbContext.DBZ.FindAsync(id);
            if (personagem is null)
                return NotFound();

            return Ok(personagem);
        }

        [HttpPost]
        public async Task<IActionResult> AddPersonagem (Personagem personagem)
        {
            if (! ModelState.IsValid)
            {
                return BadRequest();
            }
            _appDbContext.DBZ.Add(personagem);
            await _appDbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonagem (int id, Personagem personagem)
        {
            var personagemE = await _appDbContext.DBZ.FindAsync(id);
            if (personagemE is null)
                return NotFound();

            personagemE.Name = personagem.Name;
            personagemE.Race = personagem.Race;

            await _appDbContext.SaveChangesAsync();
            
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonagem (int id)
        {
             var personagem = await _appDbContext.DBZ.FindAsync(id);
             if (personagem is null)
                return NotFound();

            _appDbContext.DBZ.Remove(personagem);

            await _appDbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}