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
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ClientsController(ApplicationContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet]
        public async Task<IActionResult> GetClients()
        {
            var clients = await _context.Clients
                .Select(c => new
                {
                    c.Id,
                    c.FullName,
                    c.Phone,
                    c.Email,
                    c.CompanyName,
                    c.CreatedAt,
                    Interactions = c.Interactions.Select(i => new
                    {
                        i.Id,
                        i.Type,
                        i.Description,
                        i.Result,
                        i.InteractionDate
                    }).ToList(),
                    Files = c.Files.Select(f => new
                    {
                        f.Id,
                        f.InteractionId,
                        f.DisplayName,
                        f.SystemName,
                        f.UploadedAt
                    }).ToList()
                })
                .ToListAsync();

            return Ok(clients);
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClient(int id)
        {
            var client = await _context.Clients
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    c.Id,
                    c.FullName,
                    c.Phone,
                    c.Email,
                    c.CompanyName,
                    c.CreatedAt,
                    Interactions = c.Interactions.Select(i => new
                    {
                        i.Id,
                        i.Type,
                        i.Description,
                        i.Result,
                        i.InteractionDate
                    }).ToList(),
                    Files = c.Files.Select(f => new
                    {
                        f.Id,
                        f.InteractionId,
                        f.DisplayName,
                        f.SystemName,
                        f.UploadedAt
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            return Ok(client);
        }

        [Authorize(Roles = "admin,manager")]
        [HttpPost]
        public async Task<IActionResult> AddClient([FromBody] AddClientRequestDto request)
        {
            var client = new Client
            {
                FullName = request.FullName,
                Phone = request.Phone,
                Email = request.Email,
                CompanyName = request.CompanyName,
                CreatedAt = DateTime.UtcNow
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return Ok(client);
        }

        [Authorize(Roles = "admin,manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int id, [FromBody] UpdateClientRequestDto request)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            client.FullName = request.FullName;
            client.Phone = request.Phone;
            client.Email = request.Email;
            client.CompanyName = request.CompanyName;

            await _context.SaveChangesAsync();

            return Ok(client);
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return Ok("Клиент успешно удален");
        }
    }
}