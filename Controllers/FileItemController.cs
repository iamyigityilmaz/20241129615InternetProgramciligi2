using DosyaPortali.DTOs;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FileItemController : ControllerBase
    {
        private readonly IRepository<FileItem> _repository;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<AppUser> _userManager;

        public FileItemController(IRepository<FileItem> repository, IWebHostEnvironment env, UserManager<AppUser> userManager)
        {
            _repository = repository;
            _env = env;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFiles()
        {
            var files = await _repository.GetAllAsync();
            var fileDtos = files.Select(f => new FileItemDto
            {
                Id = f.Id,
                FileName = f.FileName,
                FilePath = f.FilePath,
                Extension = f.Extension,
                Size = f.Size,
                UploadDate = f.UploadDate
            }).ToList();

            return Ok(fileDtos);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromForm] int? categoryId)
        {
            if (file == null || file.Length == 0) return BadRequest("Dosya seçilmedi.");

            var userName = User.Identity?.Name;
            if (string.IsNullOrEmpty(userName)) return Unauthorized();

            var user = await _userManager.FindByNameAsync(userName);
            if (user == null) return BadRequest("Kullanıcı veri tabanında bulunamadı.");

            var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileItem = new FileItem
            {
                FileName = file.FileName,
                FilePath = "/uploads/" + fileName,
                Extension = Path.GetExtension(file.FileName),
                Size = file.Length,
                UploadDate = DateTime.Now,
                AppUserId = user.Id,
                CategoryId = categoryId
            };

            await _repository.AddAsync(fileItem);
            await _repository.SaveChangesAsync();

            return Ok(new { message = "Dosya başarıyla yüklendi!", fileName = file.FileName });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var file = await _repository.GetByIdAsync(id);
            if (file == null) return NotFound();

            var fullPath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, file.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            _repository.Remove(file);
            await _repository.SaveChangesAsync();

            return Ok(new { message = "Dosya silindi." });
        }
    }
}