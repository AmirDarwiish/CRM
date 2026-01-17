using CourseCenter.Api.Users.Permissions;

namespace CourseCenter.Api.Users.Permissions
{
    public static class PermissionSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Permissions.Any())
            {
                context.Permissions.AddRange(
                    new Permission { Code = "LEADS_VIEW", Name = "View Leads", Module = "Leads" },
                    new Permission { Code = "LEADS_CREATE", Name = "Create Lead", Module = "Leads" },
                    new Permission { Code = "LEADS_CONVERT", Name = "Convert Lead", Module = "Leads" }
                );
                context.SaveChanges();
            }

            // Admin gets all permissions
            var adminRole = "Admin";
            var allPermissions = context.Permissions.ToList();

            var existing = context.RolePermissions
                .Where(rp => rp.Role == adminRole)
                .Select(rp => rp.PermissionId)
                .ToHashSet();

            var toAdd = allPermissions
                .Where(p => !existing.Contains(p.Id))
                .Select(p => new RolePermission
                {
                    Role = adminRole,
                    PermissionId = p.Id
                });

            context.RolePermissions.AddRange(toAdd);
            context.SaveChanges();
        }
    }
}
