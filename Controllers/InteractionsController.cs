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
                .Select(i => new
                {
                    i.Id,
                    i.ClientId,
                    ClientName = i.Client.FullName,
                    i.Type,
                    i.Description,
                    i.Result,
                    i.InteractionDate
                })
                .ToListAsync();

            return Ok(interactions);
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInteraction(int id)
        {
            var interaction = await _context.Interactions
                .Include(i => i.Client)
                .Where(i => i.Id == id)
                .Select(i => new
                {
                    i.Id,
                    i.ClientId,
                    ClientName = i.Client.FullName,
                    i.Type,
                    i.Description,
                    i.Result,
                    i.InteractionDate
                })
                .FirstOrDefaultAsync();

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
            var clientExists = await _context.Clients.AnyAsync(c => c.Id == clientId);

            if (!clientExists)
            {
                return NotFound("Клиент не найден");
            }

            var interactions = await _context.Interactions
                .Where(i => i.ClientId == clientId)
                .Select(i => new
                {
                    i.Id,
                    i.ClientId,
                    i.Type,
                    i.Description,
                    i.Result,
                    i.InteractionDate
                })
                .ToListAsync();

            return Ok(interactions);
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

            return Ok(new
            {
                interaction.Id,
                interaction.ClientId,
                interaction.Type,
                interaction.Description,
                interaction.Result,
                interaction.InteractionDate
            });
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
            interaction.InteractionDate = DateTime.SpecifyKind(request.InteractionDate, DateTimeKind.Utc);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                interaction.Id,
                interaction.ClientId,
                interaction.Type,
                interaction.Description,
                interaction.Result,
                interaction.InteractionDate
            });
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInteraction(int id)
        {
            // Подгружаем взаимодействие вместе с привязанными файлами
            var interaction = await _context.Interactions
                .Include(i => i.Files)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (interaction == null)
            {
                return NotFound("Взаимодействие не найдено");
            }

            // Путь к папке с файлами (как в FilesController)
            var storagePath = Path.Combine(Directory.GetCurrentDirectory(), "filesStorage");

            // Удаляем физические файлы и записи из БД
            foreach (var file in interaction.Files)
            {
                var filePath = Path.Combine(storagePath, file.SystemName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                _context.ClientFiles.Remove(file);
            }

            // Теперь удаляем само взаимодействие
            _context.Interactions.Remove(interaction);
            await _context.SaveChangesAsync();

            return Ok("Взаимодействие и связанные файлы успешно удалены");
        }
    }
}