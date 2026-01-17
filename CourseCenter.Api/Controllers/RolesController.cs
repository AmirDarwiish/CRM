using CourseCenter.Api.Users.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseCenter.Api.Controllers
{
    [ApiController]
    [Route("api/roles")]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: api/roles/{roleId}/permissions
        // =========================
        [HttpGet("{roleId}/permissions")]
        public IActionResult GetRolePermissions(int roleId)
        {
            var role = _context.Roles.FirstOrDefault(r => r.Id == roleId);
            if (role == null)
                return NotFound("Role not found");

            var permissions = _context.RolePermissions
                .Where(rp => rp.Role == role.Name)
                .Include(rp => rp.Permission)
                .Select(rp => new
                {
                    rp.Permission.Code,
                    rp.Permission.Name,
                    rp.Permission.Module
                })
                .ToList();

            return Ok(permissions);
        }

        // =========================
        // POST: api/roles/{roleId}/permissions
        // =========================
        [HttpPost("{roleId}/permissions")]
        public IActionResult AssignPermissionToRole(
            int roleId,
            AssignPermissionDto dto)
        {
            var role = _context.Roles.FirstOrDefault(r => r.Id == roleId);
            if (role == null)
                return NotFound("Role not found");

            var permission = _context.Permissions
                .FirstOrDefault(p => p.Code == dto.PermissionCode);

            if (permission == null)
                return BadRequest("Invalid permission code");

            var exists = _context.RolePermissions.Any(rp =>
                rp.Role == role.Name &&
                rp.PermissionId == permission.Id);

            if (exists)
                return BadRequest("Permission already assigned");

            _context.RolePermissions.Add(new RolePermission
            {
                Role = role.Name,
                PermissionId = permission.Id
            });

            _context.SaveChanges();

            return Ok("Permission assigned successfully");
        }

        // =========================
        // DELETE: api/roles/{roleId}/permissions/{permissionCode}
        // =========================
        [HttpDelete("{roleId}/permissions/{permissionCode}")]
        public IActionResult RemovePermissionFromRole(
            int roleId,
            string permissionCode)
        {
            var role = _context.Roles.FirstOrDefault(r => r.Id == roleId);
            if (role == null)
                return NotFound("Role not found");

            var permission = _context.Permissions
                .FirstOrDefault(p => p.Code == permissionCode);

            if (permission == null)
                return NotFound("Permission not found");

            var rolePermission = _context.RolePermissions.FirstOrDefault(rp =>
                rp.Role == role.Name &&
                rp.PermissionId == permission.Id);

            if (rolePermission == null)
                return NotFound("Permission not assigned to role");

            _context.RolePermissions.Remove(rolePermission);
            _context.SaveChanges();

            return Ok("Permission removed successfully");
        }
    }
}
