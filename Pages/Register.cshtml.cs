using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Models;
using PreasticWeb.Helpers;

namespace PreasticWeb.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly CaptchaService _captchaService;

        public RegisterModel(AppDbContext context, CaptchaService captchaService)
        {
            _context = context;
            _captchaService = captchaService;
        }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً نام خود را وارد کنید")]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً نام خانوادگی خود را وارد کنید")]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً ایمیل خود را وارد کنید")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل وارد شده معتبر نیست")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً شماره تماس خود را وارد کنید")]
        [RegularExpression(@"^09[0-9]{9}$", ErrorMessage = "شماره تماس باید ۱۱ رقم و با ۰۹ شروع شود")]
        public string PhoneNumber { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً آدرس خود را وارد کنید")]
        public string Address { get; set; } = string.Empty;

        [BindProperty]
        public DateTime? BirthDate { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً رمز عبور را وارد کنید")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد")]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً تکرار رمز عبور را وارد کنید")]
        [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن مطابقت ندارند")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // ===== CAPTCHA =====
        public CaptchaChallenge Challenge { get; set; } = new();

        [BindProperty]
        public string? CaptchaId { get; set; }

        [BindProperty]
        public string? CaptchaAnswer { get; set; }

        public void OnGet()
        {
            Challenge = _captchaService.Generate();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate CAPTCHA first
            if (!_captchaService.Validate(CaptchaId, CaptchaAnswer))
            {
                ModelState.AddModelError(string.Empty, "پاسخ سوال امنیتی اشتباه است. لطفاً دوباره تلاش کنید.");
            }

            if (!ModelState.IsValid)
            {
                Challenge = _captchaService.Generate();
                return Page();
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "این ایمیل قبلاً ثبت شده است. لطفاً با ایمیل دیگری ثبت‌نام کنید.");
                Challenge = _captchaService.Generate();
                return Page();
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(Password);

            var user = new User
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Address = Address,
                BirthDate = BirthDate,
                PasswordHash = passwordHash,
                Role = "Client",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "ثبت‌نام شما با موفقیت انجام شد!";
            return RedirectToPage();
        }
    }
}