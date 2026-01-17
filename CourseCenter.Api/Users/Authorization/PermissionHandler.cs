using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CourseCenter.Api.Users.Authorization
{
    public class PermissionHandler
        : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ApplicationDbContext _context;

        public PermissionHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var role = context.User.FindFirstValue(ClaimTypes.Role);
            if (string.IsNullOrEmpty(role))
                return Task.CompletedTask;

            var hasPermission = _context.RolePermissions
                .Any(rp =>
                    rp.Role == role &&
                    rp.Permission.Code == requirement.PermissionCode
                );

            if (hasPermission)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
