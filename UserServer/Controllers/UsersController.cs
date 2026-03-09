using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserServer.Data;
using UserServer.Models;

namespace UserServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/users — возвращает только активных пользователей (не удалённых)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users
                .Where(u => !u.IsDeleted)
                .ToListAsync();
        }

        // GET: api/users/all — возвращает всех пользователей, включая удалённых (опционально)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // POST: api/users — добавляет нового пользователя
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            // Проверка на уникальность email (опционально)
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                return BadRequest("Пользователь с таким email уже существует.");
            }

            user.IsDeleted = false;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
        }

        // DELETE: api/users/5 — помечает пользователя как удалённого
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Мягкое удаление
            user.IsDeleted = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}