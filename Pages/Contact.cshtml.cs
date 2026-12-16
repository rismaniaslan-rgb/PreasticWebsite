using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit;
using System.ComponentModel.DataAnnotations;
using PreasticWeb.Helpers;

namespace PreasticWeb.Pages
{
    public class ContactModel : PageModel
    {
        // ============================================
        // BINDING PROPERTIES
        // ============================================

        [BindProperty]
        [Required(ErrorMessage = "لطفاً نام خود را وارد کنید")]
        public string Name { get; set; } = string.Empty;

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
        [Required(ErrorMessage = "لطفاً روش تماس ترجیحی را انتخاب کنید")]
        public string ContactMethod { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً موضوع را وارد کنید")]
        public string Subject { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً توضیحات خود را وارد کنید")]
        public string Message { get; set; } = string.Empty;

        [BindProperty]
        [MaxFileSize(10 * 1024 * 1024, ErrorMessage = "حجم فایل باید کمتر از ۱۰ مگابایت باشد")]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".doc", ".docx" },
            ErrorMessage = "فرمت فایل مجاز نیست. فقط تصاویر، PDF و Word مجاز هستند")]
        public IFormFile? AttachmentFile { get; set; }

        // ============================================
        // ON POST HANDLER
        // ============================================

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);

                string? attachmentFileName = null;
                string? attachmentFilePath = null;

                if (AttachmentFile != null && AttachmentFile.Length > 0)
                {
                    attachmentFileName = $"Contact_{Guid.NewGuid()}_{AttachmentFile.FileName}";
                    attachmentFilePath = Path.Combine(uploadsFolder, attachmentFileName);
                    using (var stream = new FileStream(attachmentFilePath, FileMode.Create))
                    {
                        await AttachmentFile.CopyToAsync(stream);
                    }
                }

                await SendContactEmailAsync(attachmentFileName, attachmentFilePath);

                if (attachmentFilePath != null && System.IO.File.Exists(attachmentFilePath))
                {
                    System.IO.File.Delete(attachmentFilePath);
                }

                TempData["SuccessMessage"] = "درخواست شما با موفقیت ارسال شد! اپراتور ما در اسرع وقت با شما تماس خواهد گرفت.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"خطا در ارسال درخواست: {ex.Message}");
                return Page();
            }
        }

        // ============================================
        // EMAIL SENDING LOGIC
        // ============================================

        private async Task SendContactEmailAsync(string? attachmentFileName, string? attachmentFilePath)
        {
            // ===== IRAN SERVER SMTP SETTINGS =====
            string senderEmail = "info@preastic.ir";
            string senderPassword = "gb5cvpsg35J8vTJ";  // Replace with your actual password
            string smtpServer = "preastic.ir";
            int smtpPort = 465;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("پریستیک - درخواست تماس", senderEmail));
            message.To.Add(new MailboxAddress("مدیریت پریستیک", senderEmail));
            message.Subject = $"درخواست تماس اپراتور از {Name} {LastName} - {DateTime.Now:yyyy/MM/dd HH:mm}";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.TextBody = $@"
درخواست تماس اپراتور از وب‌سایت پریستیک

----------------------------------------
نام: {Name}
نام خانوادگی: {LastName}
ایمیل: {Email}
شماره تماس: {PhoneNumber}
روش تماس ترجیحی: {ContactMethod}
موضوع: {Subject}
----------------------------------------
توضیحات:
{Message}
----------------------------------------
تاریخ و زمان: {DateTime.Now:yyyy/MM/dd HH:mm}
            ";

            if (attachmentFilePath != null && System.IO.File.Exists(attachmentFilePath))
            {
                bodyBuilder.Attachments.Add(attachmentFileName ?? "attachment", System.IO.File.ReadAllBytes(attachmentFilePath));
            }

            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                // Bypass SSL Certificate Validation
                client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(senderEmail, senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}