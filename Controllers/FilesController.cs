using backend.DbContexts;
using backend.Models.Clients;
using backend.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly string _storagePath;

        public FilesController(ApplicationContext context)
        {
            _context = context;

            _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "filesStorage");

            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        [Authorize(Roles = "admin,manager")]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromBody] FileRequestDto request)
        {
            var client = await _context.Clients.FindAsync(request.ClientId);

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            if (request.InteractionId != null)
            {
                var interaction = await _context.Interactions.FindAsync(request.InteractionId);

                if (interaction == null)
                {
                    return NotFound("Взаимодействие не найдено");
                }
            }

            var extension = Path.GetExtension(request.FileName);
            var systemName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_storagePath, systemName);

            var fileBytes = Convert.FromBase64String(request.Base64Data);

            System.IO.File.WriteAllBytes(filePath, fileBytes);

            var clientFile = new ClientFile
            {
                ClientId = request.ClientId,
                InteractionId = request.InteractionId,
                SystemName = systemName,
                DisplayName = request.FileName,
                UploadedAt = DateTime.UtcNow
            };

            _context.ClientFiles.Add(clientFile);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                clientFile.Id,
                clientFile.ClientId,
                clientFile.InteractionId,
                clientFile.DisplayName,
                clientFile.SystemName,
                clientFile.UploadedAt
            });
        }

        [Authorize(Roles = "admin,manager")]
        [HttpPost("upload-form")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFileForm([FromForm] UploadFileFormRequestDto request)
        {
            var client = await _context.Clients.FindAsync(request.ClientId);

            if (client == null)
            {
                return NotFound("Клиент не найден");
            }

            if (request.InteractionId != null)
            {
                var interaction = await _context.Interactions.FindAsync(request.InteractionId);

                if (interaction == null)
                {
                    return NotFound("Взаимодействие не найдено");
                }
            }

            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("Файл не выбран");
            }

            var extension = Path.GetExtension(request.File.FileName);
            var systemName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_storagePath, systemName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            var clientFile = new ClientFile
            {
                ClientId = request.ClientId,
                InteractionId = request.InteractionId,
                SystemName = systemName,
                DisplayName = request.File.FileName,
                UploadedAt = DateTime.UtcNow
            };

            _context.ClientFiles.Add(clientFile);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                clientFile.Id,
                clientFile.ClientId,
                clientFile.InteractionId,
                clientFile.DisplayName,
                clientFile.SystemName,
                clientFile.UploadedAt
            });
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpGet]
        public IActionResult GetFiles()
        {
            var files = _context.ClientFiles
                .Select(f => new
                {
                    f.Id,
                    f.ClientId,
                    f.InteractionId,
                    f.DisplayName,
                    f.SystemName,
                    f.UploadedAt
                })
                .ToList();

            return Ok(files);
        }

        [Authorize(Roles = "admin,manager,viewer")]
        [HttpPost("download")]
        public async Task<IActionResult> DownloadFile([FromBody] DownloadFileRequestDto request)
        {
            var file = await _context.ClientFiles.FindAsync(request.FileId);

            if (file == null)
            {
                return NotFound("Файл не найден в базе данных");
            }

            var filePath = Path.Combine(_storagePath, file.SystemName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Файл отсутствует на сервере");
            }

            var fileBytes = System.IO.File.ReadAllBytes(filePath);

            return File(fileBytes, "application/octet-stream", file.DisplayName);
        }

        [Authorize(Roles = "admin")]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteFile([FromBody] DownloadFileRequestDto request)
        {
            var file = await _context.ClientFiles.FindAsync(request.FileId);

            if (file == null)
            {
                return NotFound("Файл не найден в базе данных");
            }

            var filePath = Path.Combine(_storagePath, file.SystemName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _context.ClientFiles.Remove(file);
            await _context.SaveChangesAsync();

            return Ok("Файл успешно удален");
        }
    }
}