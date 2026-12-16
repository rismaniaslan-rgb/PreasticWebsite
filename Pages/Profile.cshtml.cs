using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Models;
using PreasticWeb.Authorization;

namespace PreasticWeb.Pages
{
    [RequireRole]   // Any logged-in user
    public class ProfileModel : PageModel
    {
        private readonly AppDbContext _context;

        public ProfileModel(AppDbContext context)
        {
            _context = context;
        }

        // ===== DISPLAY =====
        public User? CurrentUser { get; set; }

        // ===== PROFILE EDIT BINDINGS =====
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

        // ===== PASSWORD CHANGE BINDINGS =====
        [BindProperty]
        [Required(ErrorMessage = "لطفاً رمز عبور فعلی خود را وارد کنید")]
        public string CurrentPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً رمز عبور جدید را وارد کنید")]
        [MinLength(6, ErrorMessage = "رمز عبور جدید باید حداقل ۶ کاراکتر باشد")]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً تکرار رمز عبور جدید را وارد کنید")]
        [Compare("NewPassword", ErrorMessage = "رمز عبور جدید و تکرار آن مطابقت ندارند")]
        public string ConfirmNewPassword { get; set; } = string.Empty;

        // ============================================
        // ON GET — Load current user info
        // ============================================
        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Login");
            }

            CurrentUser = await _context.Users.FindAsync(userId);
            if (CurrentUser == null)
            {
                HttpContext.Session.Clear();
                return RedirectToPage("/Login");
            }

            // Pre-fill form fields with current values
            FirstName = CurrentUser.FirstName;
            LastName = CurrentUser.LastName;
            Email = CurrentUser.Email;
            PhoneNumber = CurrentUser.PhoneNumber;
            Address = CurrentUser.Address;
            BirthDate = CurrentUser.BirthDate;

            return Page();
        }

        // ============================================
        // ON POST — Update Profile Info
        // ============================================
        public async Task<IActionResult> OnPostUpdateProfileAsync()
        {
            // Only validate profile fields (ignore password fields)
            ModelState.Remove(nameof(CurrentPassword));
            ModelState.Remove(nameof(NewPassword));
            ModelState.Remove(nameof(ConfirmNewPassword));

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Login");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToPage("/Login");
            }

            // ============================================
            // GUARD: Block email change if already verified
            // ============================================
            if (user.EmailVerified && !string.Equals(user.Email, Email, StringComparison.OrdinalIgnoreCase))
            {
                // Silently revert to the original verified email
                Email = user.Email;
                ModelState.Remove(nameof(Email));
            }

            if (!ModelState.IsValid)
            {
                CurrentUser = user;
                return Page();
            }

            // Check if the new email belongs to another user
            var emailInUse = await _context.Users
                .AnyAsync(u => u.Email == Email && u.Id != userId);

            if (emailInUse)
            {
                ModelState.AddModelError("Email", "این ایمیل توسط کاربر دیگری استفاده می‌شود.");
                CurrentUser = user;
                return Page();
            }

            // Update fields
            user.FirstName = FirstName;
            user.LastName = LastName;
            user.Email = Email;
            user.PhoneNumber = PhoneNumber;
            user.Address = Address;
            user.BirthDate = BirthDate;

            await _context.SaveChangesAsync();

            // Update session display name + email
            HttpContext.Session.SetString("Username", user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);

            TempData["ProfileSuccess"] = "اطلاعات پروفایل با موفقیت به‌روزرسانی شد.";
            return RedirectToPage();
        }

        // ============================================
        // ON POST — Change Password
        // ============================================
        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            // Only validate password fields
            ModelState.Remove(nameof(FirstName));
            ModelState.Remove(nameof(LastName));
            ModelState.Remove(nameof(Email));
            ModelState.Remove(nameof(PhoneNumber));
            ModelState.Remove(nameof(Address));

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid)
            {
                // Reload user + repopulate profile form
                CurrentUser = await _context.Users.FindAsync(userId);
                if (CurrentUser != null)
                {
                    FirstName = CurrentUser.FirstName;
                    LastName = CurrentUser.LastName;
                    Email = CurrentUser.Email;
                    PhoneNumber = CurrentUser.PhoneNumber;
                    Address = CurrentUser.Address;
                    BirthDate = CurrentUser.BirthDate;
                }
                return Page();
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToPage("/Login");
            }

            // Verify current password
            bool currentIsValid = BCrypt.Net.BCrypt.Verify(CurrentPassword, user.PasswordHash);
            if (!currentIsValid)
            {
                ModelState.AddModelError("CurrentPassword", "رمز عبور فعلی اشتباه است.");
                CurrentUser = user;
                FirstName = user.FirstName;
                LastName = user.LastName;
                Email = user.Email;
                PhoneNumber = user.PhoneNumber;
                Address = user.Address;
                BirthDate = user.BirthDate;
                return Page();
            }

            // Hash and save new password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
            await _context.SaveChangesAsync();

            TempData["PasswordSuccess"] = "رمز عبور با موفقیت تغییر کرد.";
            return RedirectToPage();
        }
    }
}