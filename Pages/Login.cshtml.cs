using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Models;
using PreasticWeb.Helpers;

namespace PreasticWeb.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly CaptchaService _captchaService;

        // ===== Constants =====
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;

        public LoginModel(AppDbContext context, CaptchaService captchaService)
        {
            _context = context;
            _captchaService = captchaService;
        }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً ایمیل خود را وارد کنید")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل وارد شده معتبر نیست")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً رمز عبور خود را وارد کنید")]
        public string Password { get; set; } = string.Empty;

        // ===== CAPTCHA =====
        public CaptchaChallenge Challenge { get; set; } = new();

        [BindProperty]
        public string? CaptchaId { get; set; }

        [BindProperty]
        public string? CaptchaAnswer { get; set; }

        // ===== LOCKOUT STATE =====
        public bool IsLockedOut { get; set; } = false;
        public int LockoutMinutesLeft { get; set; } = 0;

        // ============================================
        // ON GET
        // ============================================
        public IActionResult OnGet()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (!string.IsNullOrEmpty(userRole))
            {
                return RedirectToPage("/Dashboard");
            }

            Challenge = _captchaService.Generate();
            return Page();
        }

        // ============================================
        // ON POST
        // ============================================
        public async Task<IActionResult> OnPostAsync()
        {
            // --- 1. CAPTCHA check ---
            if (!_captchaService.Validate(CaptchaId, CaptchaAnswer))
            {
                ModelState.AddModelError(string.Empty, "پاسخ سوال امنیتی اشتباه است. لطفاً دوباره تلاش کنید.");
            }

            if (!ModelState.IsValid)
            {
                Challenge = _captchaService.Generate();
                return Page();
            }

            // --- 2. Find user ---
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);

            // If user doesn't exist, show generic message
            if (user == null)
            {
                TempData["ErrorMessage"] = "ایمیل یا رمز عبور اشتباه است.";
                Challenge = _captchaService.Generate();
                return Page();
            }

            // --- 3. Is account disabled? ---
            if (!user.IsActive)
            {
                TempData["ErrorMessage"] = "حساب کاربری شما غیرفعال شده است. لطفاً با پشتیبانی تماس بگیرید.";
                Challenge = _captchaService.Generate();
                return Page();
            }

            // --- 4. Is account locked? ---
            if (user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
            {
                int minutesLeft = (int)Math.Ceiling((user.LockoutEnd.Value - DateTime.Now).TotalMinutes);
                IsLockedOut = true;
                LockoutMinutesLeft = minutesLeft;
                ModelState.AddModelError(string.Empty,
                    $"حساب شما به دلیل تلاش‌های ناموفق موقتاً قفل شده است. لطفاً {minutesLeft} دقیقه دیگر دوباره تلاش کنید.");
                Challenge = _captchaService.Generate();
                return Page();
            }

            // --- 5. If lockout has expired, reset the counter ---
            if (user.LockoutEnd != null && user.LockoutEnd <= DateTime.Now)
            {
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;
                // Don't save yet — only save if password is wrong below
            }

            // --- 6. Verify password ---
            bool passwordIsValid = BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash);

            if (!passwordIsValid)
            {
                // Increment failed attempts
                user.FailedLoginAttempts++;

                // Lock if threshold reached
                if (user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.LockoutEnd = DateTime.Now.AddMinutes(LockoutMinutes);
                    await _context.SaveChangesAsync();

                    IsLockedOut = true;
                    LockoutMinutesLeft = LockoutMinutes;
                    ModelState.AddModelError(string.Empty,
                        $"حساب شما به دلیل {MaxFailedAttempts} تلاش ناموفق، به مدت {LockoutMinutes} دقیقه قفل شد.");
                    Challenge = _captchaService.Generate();
                    return Page();
                }

                await _context.SaveChangesAsync();

                int remaining = MaxFailedAttempts - user.FailedLoginAttempts;
                TempData["ErrorMessage"] = $"ایمیل یا رمز عبور اشتباه است. ({remaining} تلاش باقی‌مانده)";
                Challenge = _captchaService.Generate();
                return Page();
            }

            // ============================================
            // SUCCESS — reset counters and log in
            // ============================================
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("Username", user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);

            if (user.Role == "Admin")
                return RedirectToPage("/Admin");

            return RedirectToPage("/Dashboard");
        }
    }
}