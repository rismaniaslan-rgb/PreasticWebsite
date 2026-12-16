using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Models;

namespace PreasticWeb.Pages
{
    public class ResetPasswordModel : PageModel
    {
        private readonly AppDbContext _context;

        public ResetPasswordModel(AppDbContext context)
        {
            _context = context;
        }

        // ===== State =====
        public bool TokenIsValid { get; set; } = false;

        // ===== Bindings =====
        [BindProperty]
        public string Token { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً رمز عبور جدید را وارد کنید")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد")]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً تکرار رمز عبور را وارد کنید")]
        [Compare("NewPassword", ErrorMessage = "رمز عبور و تکرار آن مطابقت ندارند")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // ============================================
        // ON GET — Validate the token
        // ============================================
        public async Task<IActionResult> OnGetAsync(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                TokenIsValid = false;
                return Page();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == token &&
                u.PasswordResetExpiry != null &&
                u.PasswordResetExpiry > DateTime.Now);

            if (user == null)
            {
                TokenIsValid = false;
                return Page();
            }

            Token = token;
            TokenIsValid = true;
            return Page();
        }

        // ============================================
        // ON POST — Reset the password
        // ============================================
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                TokenIsValid = true;
                return Page();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == Token &&
                u.PasswordResetExpiry != null &&
                u.PasswordResetExpiry > DateTime.Now);

            if (user == null)
            {
                TokenIsValid = false;
                return Page();
            }

            // Save new password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);

            // Invalidate token (single-use)
            user.PasswordResetToken = null;
            user.PasswordResetExpiry = null;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "رمز عبور شما با موفقیت تغییر کرد. اکنون می‌توانید وارد شوید.";
            return RedirectToPage("/Login");
        }
    }
}