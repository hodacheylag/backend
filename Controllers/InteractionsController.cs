using backend.DbContexts;
using backend.Models.Clients;
using backend.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InteractionsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public InteractionsController(ApplicationContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet]
        public async Task<IActionResult> GetInteractions()
        {
            var interactions = await _context.Interactions
                .Include(i => i.Client)
                .Include(i => i.Files)
                .ToListAsync();

            return Ok(interactions);
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInteraction(int id)
        {
            var interaction = await _context.Interactions
                .Include(i => i.Client)
                .Include(i => i.Files)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (interaction == null)
            {
                return NotFound("Взаимодействие не найдено");
            }

            return Ok(interaction);
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetClientInteractions(int clientId)
        {
            var client = await _context.Clients
                .Include(c => c.Interactions)
                .ThenInclude(i => i.Files)
                .FirstOrDefaultAsync(c => c.Id == clientId);

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            return Ok(client.Interactions);
        }

        [Authorize(Roles = "admin,manager")]
        [HttpPost]
        public async Task<IActionResult> AddInteraction([FromBody] AddInteractionRequestDto request)
        {
            var client = await _context.Clients.FindAsync(request.ClientId);

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            var interaction = new Interaction
            {
                ClientId = request.ClientId,
                Type = request.Type,
                Description = request.Description,
                Result = request.Result,
                InteractionDate = DateTime.SpecifyKind(request.InteractionDate, DateTimeKind.Utc)
            };

            _context.Interactions.Add(interaction);
            await _context.SaveChangesAsync();

            return Ok(interaction);
        }

        [Authorize(Roles = "admin,manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInteraction(int id, [FromBody] UpdateInteractionRequestDto request)
        {
            var interaction = await _context.Interactions.FindAsync(id);

            if (interaction == null)
            {
                return NotFound("Взаимодействие не найдено");
            }

            interaction.Type = request.Type;
            interaction.Description = request.Description;
            interaction.Result = request.Result;
            interaction.InteractionDate = request.InteractionDate;

            await _context.SaveChangesAsync();

            return Ok(interaction);
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInteraction(int id)
        {
            var interaction = await _context.Interactions.FindAsync(id);

            if (interaction == null)
            {
                return NotFound("Взаимодействие не найдено");
            }

            _context.Interactions.Remove(interaction);
            await _context.SaveChangesAsync();

            return Ok("Взаимодействие успешно удалено");
        }
    }
}