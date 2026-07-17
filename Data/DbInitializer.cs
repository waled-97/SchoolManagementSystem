using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Data;

public static class DbInitializer
{
    public static async Task SeedIdentityAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = { "Admin", "Teacher", "Student", "Parent" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var admin = await CreateUser(userManager, "admin@school.test", "مدير النظام", "Admin");
        var teacher = await CreateUser(userManager, "teacher@school.test", "وليد حيدر", "Teacher");
        var student = await CreateUser(userManager, "student@school.test", "عبدالله ناعس", "Student");
        var parent = await CreateUser(userManager, "parent@school.test", "محمد ناعس", "Parent");

        var db = services.GetRequiredService<ApplicationDbContext>();
        await LinkProfilesToLoginAccounts(db, teacher, student, parent);
    }

    private static async Task<ApplicationUser?> CreateUser(UserManager<ApplicationUser> userManager, string email, string fullName, string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return existing;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            UserType = role
        };

        var result = await userManager.CreateAsync(user, "123456");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
            return user;
        }
        return null;
    }

    private static async Task LinkProfilesToLoginAccounts(ApplicationDbContext db, ApplicationUser? teacherUser, ApplicationUser? studentUser, ApplicationUser? parentUser)
    {
        if (teacherUser != null)
        {
            var teacher = await db.Teachers.FirstOrDefaultAsync(x => x.Email == teacherUser.Email);
            if (teacher != null && teacher.ApplicationUserId != teacherUser.Id) teacher.ApplicationUserId = teacherUser.Id;
        }
        if (studentUser != null)
        {
            var student = await db.Students.FirstOrDefaultAsync(x => x.Email == studentUser.Email);
            if (student != null && student.ApplicationUserId != studentUser.Id) student.ApplicationUserId = studentUser.Id;
        }
        if (parentUser != null)
        {
            var parent = await db.Parents.FirstOrDefaultAsync(x => x.Email == parentUser.Email);
            if (parent != null && parent.ApplicationUserId != parentUser.Id) parent.ApplicationUserId = parentUser.Id;
        }
        await db.SaveChangesAsync();
    }
}
