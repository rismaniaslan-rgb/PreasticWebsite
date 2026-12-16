using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using PreasticWeb.Models;

namespace PreasticWeb.Pages
{
    public class VerifyEmailModel : PageModel
    {
        private readonly AppDbContext _context;

        public VerifyEmailModel(AppDbContext context)
        {
            _context = context;
        }

        // ============================================
        // HANDLER: Send 6-digit code
        // ============================================
        public async Task<IActionResult> OnPostSendCodeAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return new JsonResult(new { success = false, message = "لطفاً ابتدا وارد شوید." });
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return new JsonResult(new { success = false, message = "کاربر یافت نشد." });
            }

            if (user.EmailVerified)
            {
                return new JsonResult(new { success = false, message = "ایمیل شما قبلاً تایید شده است." });
            }

            // Generate 6-digit code
            string code = Random.Shared.Next(100000, 999999).ToString();

            user.EmailVerificationCode = code;
            user.EmailVerificationExpiry = DateTime.Now.AddMinutes(10);
            await _context.SaveChangesAsync();

            try
            {
                await SendVerificationEmailAsync(user.Email, user.FirstName, code);
                return new JsonResult(new { success = true, message = "کد تایید ارسال شد. لطفاً صندوق ایمیل خود را بررسی کنید." });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "خطا در ارسال ایمیل: " + ex.Message });
            }
        }

        // ============================================
        // HANDLER: Verify the entered code
        // ============================================
        public async Task<IActionResult> OnPostVerifyCodeAsync([FromBody] VerifyCodeRequest request)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return new JsonResult(new { success = false, message = "لطفاً ابتدا وارد شوید." });
            }

            string code = request?.Code ?? string.Empty;

            if (string.IsNullOrWhiteSpace(code) || code.Length != 6)
            {
                return new JsonResult(new { success = false, message = "کد باید ۶ رقم باشد." });
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return new JsonResult(new { success = false, message = "کاربر یافت نشد." });
            }

            if (user.EmailVerified)
            {
                return new JsonResult(new { success = true, message = "ایمیل شما قبلاً تایید شده است.", alreadyVerified = true });
            }

            if (string.IsNullOrEmpty(user.EmailVerificationCode))
            {
                return new JsonResult(new { success = false, message = "ابتدا درخواست ارسال کد را ثبت کنید." });
            }

            if (user.EmailVerificationExpiry == null || user.EmailVerificationExpiry < DateTime.Now)
            {
                return new JsonResult(new { success = false, message = "کد منقضی شده است. لطفاً کد جدید دریافت کنید." });
            }

            if (user.EmailVerificationCode != code.Trim())
            {
                return new JsonResult(new { success = false, message = "کد وارد شده اشتباه است." });
            }

            user.EmailVerified = true;
            user.EmailVerifiedAt = DateTime.Now;
            user.EmailVerificationCode = null;
            user.EmailVerificationExpiry = null;
            await _context.SaveChangesAsync();

            return new JsonResult(new { success = true, message = "ایمیل شما با موفقیت تایید شد." });
        }

        // Add this class at the bottom of the file (inside namespace but outside the page class)
        public class VerifyCodeRequest
        {
            public string Code { get; set; } = string.Empty;
        }

        // ============================================
        // Private: Send the no-reply verification email
        // ============================================
        private async Task SendVerificationEmailAsync(string toEmail, string firstName, string code)
        {
            // ===== SAME SMTP SETTINGS AS YOUR OTHER PAGES =====
            string senderEmail = "info@preastic.ir";
            string senderPassword = "gb5cvpsg35J8vTJ";  // ← Your real password
            string smtpServer = "preastic.ir";
            int smtpPort = 465;

            var message = new MimeMessage();

            // No-reply: from = info@ (as your mailbox), reply-to = noreply@
            message.From.Add(new MailboxAddress("پریستیک - سامانه تایید ایمیل", senderEmail));
            message.To.Add(new MailboxAddress(firstName, toEmail));
            message.ReplyTo.Add(new MailboxAddress("No Reply", senderEmail));
            message.Subject = "کد تایید ایمیل شما - پریستیک";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = $@"
                <div dir='rtl' style='font-family: Tahoma, Arial, sans-serif; background: #f5f7fa; padding: 40px 20px;'>
                    <div style='max-width: 520px; margin: 0 auto; background: #ffffff; border-radius: 20px; overflow: hidden; box-shadow: 0 8px 32px rgba(0,86,214,0.08);'>
                        <div style='background: linear-gradient(135deg, #0056D6 0%, #003d9e 100%); padding: 30px; text-align: center;'>
                            <h1 style='color: #ffffff; margin: 0; font-size: 22px;'>تایید ایمیل پریستیک</h1>
                        </div>
                        <div style='padding: 30px; color: #1E2329;'>
                            <p style='font-size: 15px;'>سلام <strong>{firstName}</strong> عزیز،</p>
                            <p style='font-size: 14px; color: #6B7280; line-height: 1.8;'>
                                کد تایید ایمیل شما به شرح زیر است. لطفاً این کد را در پنجره باز شده در سایت وارد کنید.
                            </p>
                            <div style='background: #e8f0fe; border: 2px dashed #0056D6; border-radius: 14px; padding: 24px; text-align: center; margin: 24px 0;'>
                                <div style='font-size: 42px; font-weight: 900; letter-spacing: 8px; color: #0056D6; font-family: monospace;'>
                                    {code}
                                </div>
                            </div>
                            <p style='font-size: 13px; color: #6B7280; line-height: 1.8;'>
                                ⏱ این کد فقط <strong>۱۰ دقیقه</strong> اعتبار دارد.
                            </p>
                            <p style='font-size: 13px; color: #6B7280; line-height: 1.8;'>
                                اگر شما این درخواست را ثبت نکرده‌اید، این ایمیل را نادیده بگیرید.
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