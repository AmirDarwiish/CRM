using CourseCenter.Api.Users;
using CourseCenter.Api.Users.DTOs;
using CourseCenter.Api.Users.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseCenter.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: api/users
        // =========================
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.IsActive,
                    Roles = u.UserRoles
                        .Select(ur => ur.Role.Name)
                        .ToList()
                })
                .ToList();

            return Ok(users);
        }

        // =========================
        // POST: api/users
        // Add Employee
        // =========================
        [HttpPost]
        public IActionResult CreateUser(CreateUserDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            var role = _context.Roles.FirstOrDefault(r => r.Id == dto.RoleId);
            if (role == null)
                return BadRequest("Invalid role");

            var hasher = new PasswordHasher<User>();

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            _context.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });

            _context.SaveChanges();

            return Ok("User created successfully");
        }

        // =========================
        // PUT: api/users/change-role
        // Change User Role
        // =========================
        [HttpPut("change-role")]
        public IActionResult ChangeUserRole(ChangeUserRoleDto dto)
        {
            var user = _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefault(u => u.Id == dto.UserId);

            if (user == null)
                return NotFound("User not found");

            var role = _context.Roles.FirstOrDefault(r => r.Id == dto.RoleId);
            if (role == null)
                return BadRequest("Invalid role");

            _context.UserRoles.RemoveRange(user.UserRoles);

            _context.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });

            _context.SaveChanges();

            return Ok("Role updated successfully");
        }

        // =========================
        // PUT: api/users/{id}/disable
        // Disable User
        // =========================
        [HttpPut("{id}/disable")]
        public IActionResult DisableUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found");

            user.IsActive = false;
            _context.SaveChanges();

            return Ok("User disabled successfully");
        }
    }
}
