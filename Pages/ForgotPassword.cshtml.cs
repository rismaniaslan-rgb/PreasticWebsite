using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using PreasticWeb.Helpers;
using PreasticWeb.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace PreasticWeb.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CaptchaService _captchaService;

        // add to constructor parameter list:
        public ForgotPasswordModel(AppDbContext context, IHttpContextAccessor httpContextAccessor, CaptchaService captchaService)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _captchaService = captchaService;
        }

        // Add these properties:
        public CaptchaChallenge Challenge { get; set; } = new();

        [BindProperty]
        public string? CaptchaId { get; set; }

        [BindProperty]
        public string? CaptchaAnswer { get; set; }

        public ForgotPasswordModel(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً ایمیل خود را وارد کنید")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل وارد شده معتبر نیست")]
        public string Email { get; set; } = string.Empty;

        public void OnGet()
        {
            Challenge = _captchaService.Generate();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!_captchaService.Validate(CaptchaId, CaptchaAnswer))
                {
                    ModelState.AddModelError(string.Empty, "پاسخ سوال امنیتی اشتباه است. لطفاً دوباره تلاش کنید.");
                }

                if (!ModelState.IsValid)
                {
                    Challenge = _captchaService.Generate();
                    return Page();
                }

                const string genericMessage = "اگر ایمیل وارد شده در سیستم ثبت شده باشد، لینک بازیابی برای آن ارسال خواهد شد.";

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);

                if (user == null || !user.IsActive)
                {
                    TempData["SuccessMessage"] = genericMessage;
                    return RedirectToPage();
                }

                string token = GenerateSecureToken();
                user.PasswordResetToken = token;
                user.PasswordResetExpiry = DateTime.Now.AddMinutes(30);
                await _context.SaveChangesAsync();

                var request = _httpContextAccessor.HttpContext?.Request;
                string baseUrl = $"{request?.Scheme}://{request?.Host}";
                string resetLink = $"{baseUrl}/ResetPassword?token={token}";

                try
                {
                    await SendResetEmailAsync(user.Email, user.FirstName, resetLink);
                }
                catch
                {
                    // SMTP failures are silent — don't reveal to client
                }

                TempData["SuccessMessage"] = genericMessage;
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "خطای داخلی: " + ex.Message;
                Challenge = _captchaService.Generate();
                return Page();
            }
        }

        // ============================================
        // Helpers
        // ============================================
        private static string GenerateSecureToken()
        {
            var bytes = new byte[48]; // 48 bytes → 64 chars in Base64URL
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        private async Task SendResetEmailAsync(string toEmail, string firstName, string resetLink)
        {
            // ===== SAME SMTP SETTINGS =====
            string senderEmail = "info@preastic.ir";
            string senderPassword = "gb5cvpsg35J8vTJ";  // ← Your real password
            string smtpServer = "preastic.ir";
            int smtpPort = 465;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("پریستیک - بازیابی رمز عبور", senderEmail));
            message.To.Add(new MailboxAddress(firstName, toEmail));
            message.ReplyTo.Add(new MailboxAddress("No Reply", senderEmail));
            message.Subject = "بازیابی رمز عبور - پریستیک";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = $@"
                <div dir='rtl' style='font-family: Tahoma, Arial, sans-serif; background: #f5f7fa; padding: 40px 20px;'>
                    <div style='max-width: 520px; margin: 0 auto; background: #ffffff; border-radius: 20px; overflow: hidden; box-shadow: 0 8px 32px rgba(0,86,214,0.08);'>
                        <div style='background: linear-gradient(135deg, #0056D6 0%, #003d9e 100%); padding: 30px; text-align: center;'>
                            <h1 style='color: #ffffff; margin: 0; font-size: 22px;'>بازیابی رمز عبور</h1>
                        </div>
                        <div style='padding: 30px; color: #1E2329;'>
                            <p style='font-size: 15px;'>سلام <strong>{firstName}</strong> عزیز،</p>
                            <p style='font-size: 14px; color: #6B7280; line-height: 1.8;'>
                                درخواست بازیابی رمز عبور برای حساب کاربری شما ثبت شده است. برای تنظیم رمز عبور جدید، روی دکمه زیر کلیک کنید.
                            </p>
                            <div style='text-align: center; margin: 28px 0;'>
                                <a href='{resetLink}'
                                   style='display: inline-block; padding: 14px 34px; background: linear-gradient(135deg, #0056D6, #3b82f6); color: #ffffff; text-decoration: none; border-radius: 60px; font-weight: 700; font-size: 15px;'>
                                    تنظیم رمز عبور جدید
                                </a>
                            </div>
                            <p style='font-size: 13px; color: #6B7280; line-height: 1.8;'>
                                ⏱ این لینک فقط <strong>۳۰ دقیقه</strong> اعتبار دارد.
                            </p>
                            <p style='font-size: 13px; color: #6B7280; line-height: 1.8;'>
                                اگر شما این درخواست را ثبت نکرده‌اید، این ایمیل را نادیده بگیرید. رمز عبور شما تغییر نخواهد کرد.
                            </p>
                            <hr style='border: none; border-top: 1px solid #E5E7EB; margin: 20px 0;' />
                            <p style='font-size: 12px; color: #9CA3AF; text-align: center; margin: 0;'>
                                این یک ایمیل خودکار است. لطفاً به آن پاسخ ندهید.
                            </p>
                        </div>
                    </div>
                </div>
            ";

            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.ServerCertificateValidationCallback = (s, cert, chain, errors) => true;
                await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(senderEmail, senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}