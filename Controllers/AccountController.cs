using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public IActionResult Selection()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View();
    }

    [AllowAnonymous]
    public IActionResult Login(string role = "Student")
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        role = NormalizeLoginRole(role);
        return View(new LoginViewModel { Role = role });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.Role = NormalizeLoginRole(model.Role);
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "البريد الإلكتروني غير موجود");
            return View(model);
        }

        if (!await _userManager.IsInRoleAsync(user, model.Role))
        {
            ModelState.AddModelError(string.Empty, "نوع الحساب المختار لا يطابق هذا المستخدم");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
            return RedirectToAction("Index", "Dashboard");

        ModelState.AddModelError(string.Empty, "كلمة المرور غير صحيحة");
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Register(string role = "Student")
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        role = NormalizePublicRole(role);
        return View(new RegisterViewModel { Role = role });
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        model.Role = NormalizePublicRole(model.Role);
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true,
            FullName = model.FullName,
            UserType = model.Role
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, model.Role);
            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Dashboard");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Selection));
    }

    private static string NormalizePublicRole(string? role)
    {
        // التسجيل العام مسموح فقط للطالب أو ولي الأمر.
        // حساب المدير والمعلم يتم إنشاؤهما من البذور أو من لوحة المدير، حتى لا يستطيع أي مستخدم أخذ صلاحيات الإدارة.
        return role == "Parent" ? "Parent" : "Student";
    }

    private static string NormalizeLoginRole(string? role)
    {
        return role switch
        {
            "Admin" => "Admin",
            "Teacher" => "Teacher",
            "Parent" => "Parent",
            _ => "Student"
        };
    }

    public IActionResult AccessDenied() => View();
}
