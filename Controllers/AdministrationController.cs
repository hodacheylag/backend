using backend.DbContexts;
using backend.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Authorize(Roles = "admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdministrationController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public AdministrationController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet("getusers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.Login,
                    u.Role
                })
                .OrderBy(u => u.Id)
                .ToListAsync();

            return Ok(users);
        }

        [HttpPatch("setuserrole")]
        public async Task<IActionResult> SetUserRole([FromBody] SetRoleRequestDto request)
        {
            var user = await _context.Users.FindAsync(request.UserId);

            if (user == null)
            {
                return NotFound("Пользователь не найден");
            }

            if (request.RoleName != "admin" && request.RoleName != "manager" && request.RoleName != "viewer")
            {
                return BadRequest("Недопустимая роль. Используйте admin, manager или viewer");
            }

            user.Role = request.RoleName;
            await _context.SaveChangesAsync();

            return Ok(new { user.Id, user.Login, user.Role });
        }
    }
}