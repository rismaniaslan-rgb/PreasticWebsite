using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Helpers;
using PreasticWeb.Models;

namespace PreasticWeb.Pages
{
    public class QuoteModel : PageModel
    {
        private readonly AppDbContext _context;

        public QuoteModel(AppDbContext context)
        {
            _context = context;
        }

        // ===== CALCULATOR DATA (loaded from Admin panel) =====
        public SiteSettings Settings { get; set; } = new();

        // ===== FORM BINDINGS =====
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
        [Required(ErrorMessage = "لطفاً نوع ماده را انتخاب کنید")]
        public string Material { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "لطفاً تعداد قطعات را وارد کنید")]
        [Range(1, 100000, ErrorMessage = "تعداد باید حداقل ۱ باشد")]
        public int Quantity { get; set; }

        [BindProperty]
        public string Description { get; set; } = string.Empty;

        [BindProperty]
        [MaxFileSize(25 * 1024 * 1024, ErrorMessage = "حجم فایل STL باید کمتر از ۲۵ مگابایت باشد")]
        [AllowedExtensions(new string[] { ".stl", ".obj", ".3mf" }, ErrorMessage = "فقط فایل‌های با پسوند .stl، .obj یا .3mf مجاز هستند")]
        public IFormFile? StlFile { get; set; }

        [BindProperty]
        [MaxFileSize(10 * 1024 * 1024, ErrorMessage = "حجم هر تصویر باید کمتر از ۱۰ مگابایت باشد")]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }, ErrorMessage = "فرمت تصویر مجاز نیست")]
        public List<IFormFile>? ImageFiles { get; set; }

        [BindProperty]
        [MaxFileSize(50 * 1024 * 1024, ErrorMessage = "حجم هر ویدیو باید کمتر از ۵۰ مگابایت باشد")]
        [AllowedExtensions(new string[] { ".mp4", ".webm", ".mov", ".avi" }, ErrorMessage = "فرمت ویدیو مجاز نیست")]
        public List<IFormFile>? VideoFiles { get; set; }

        // ============================================
        // ON GET — Load SiteSettings for the calculator
        // ============================================
        public async Task<IActionResult> OnGetAsync()
        {
            Settings = await _context.SiteSettings.FindAsync(1) ?? new SiteSettings();
            return Page();
        }

        // ============================================
        // ON POST — Send the quote request email
        // ============================================
        public async Task<IActionResult> OnPostAsync()
        {
            // Reload settings so the calculator still renders on validation errors
            Settings = await _context.SiteSettings.FindAsync(1) ?? new SiteSettings();

            bool hasStl = StlFile != null && StlFile.Length > 0;
            bool hasImages = ImageFiles != null && ImageFiles.Count > 0 && ImageFiles.Any(f => f.Length > 0);
            bool hasVideos = VideoFiles != null && VideoFiles.Count > 0 && VideoFiles.Any(f => f.Length > 0);

            if (!hasStl && !hasImages && !hasVideos)
            {
                ModelState.AddModelError(string.Empty, "لطفاً حداقل یکی از موارد زیر را آپلود کنید: فایل STL، تصویر یا ویدیو");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);

                List<string> uploadedFileNames = new List<string>();

                if (hasStl)
                {
                    string stlFileName = $"STL_{Guid.NewGuid()}_{StlFile!.FileName}";
                    string stlPath = Path.Combine(uploadsFolder, stlFileName);
                    using (var stream = new FileStream(stlPath, FileMode.Create))
                    {
                        await StlFile.CopyToAsync(stream);
                    }
                    uploadedFileNames.Add(stlFileName);
                }

                if (hasImages)
                {
                    foreach (var image in ImageFiles!)
                    {
                        if (image.Length > 0)
                        {
                            string imgFileName = $"IMG_{Guid.NewGuid()}_{image.FileName}";
                            string imgPath = Path.Combine(uploadsFolder, imgFileName);
                            using (var stream = new FileStream(imgPath, FileMode.Create))
                            {
                                await image.CopyToAsync(stream);
                            }
                            uploadedFileNames.Add(imgFileName);
                        }
                    }
                }

                if (hasVideos)
                {
                    foreach (var video in VideoFiles!)
                    {
                        if (video.Length > 0)
                        {
                            string vidFileName = $"VID_{Guid.NewGuid()}_{video.FileName}";
                            string vidPath = Path.Combine(uploadsFolder, vidFileName);
                            using (var stream = new FileStream(vidPath, FileMode.Create))
                            {
                                await video.CopyToAsync(stream);
                            }
                            uploadedFileNames.Add(vidFileName);
                        }
                    }
                }

                await SendEmailWithMultipleAttachmentsAsync(uploadedFileNames, uploadsFolder);

                foreach (var fileName in uploadedFileNames)
                {
                    string filePath = Path.Combine(uploadsFolder, fileName);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                TempData["SuccessMessage"] = "درخواست شما با موفقیت ارسال شد! ما در اسرع وقت با شما تماس خواهیم گرفت.";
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
        private async Task SendEmailWithMultipleAttachmentsAsync(List<string> fileNames, string uploadsFolder)
        {
            string senderEmail = "info@preastic.ir";
            string senderPassword = "gb5cvpsg35J8vTJ"; // ← Your real password
            string smtpServer = "preastic.ir";
            int smtpPort = 465;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("پریستیک - درخواست قیمت", senderEmail));
            message.To.Add(new MailboxAddress("مدیریت پریستیک", senderEmail));
            message.Subject = $"درخواست قیمت جدید از {Name} {LastName} - {DateTime.Now:yyyy/MM/dd HH:mm}";

            var bodyBuilder = new BodyBuilder();

            string hasSTL = fileNames.Any(f => f.StartsWith("STL_")) ? "✅ بله" : "❌ خیر";
            string hasImages = fileNames.Any(f => f.StartsWith("IMG_")) ? "✅ بله" : "❌ خیر";
            string hasVideos = fileNames.Any(f => f.StartsWith("VID_")) ? "✅ بله" : "❌ خیر";

            bodyBuilder.TextBody = $@"
درخواست قیمت جدید از وب‌سایت پریستیک

----------------------------------------
نام: {Name}
نام خانوادگی: {LastName}
ایمیل: {Email}
شماره تماس: {PhoneNumber}
نوع ماده: {Material}
تعداد قطعات: {Quantity}
توضیحات: {Description ?? "بدون توضیح"}

فایل‌های ارسال شده:
- فایل STL/OBJ/3MF: {hasSTL}
- تصاویر: {hasImages}
- ویدیوها: {hasVideos}
----------------------------------------
تعداد کل فایل‌ها: {fileNames.Count}
تاریخ و زمان: {DateTime.Now:yyyy/MM/dd HH:mm}
            ";

            foreach (var fileName in fileNames)
            {
                string filePath = Path.Combine(uploadsFolder, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    bodyBuilder.Attachments.Add(fileName, System.IO.File.ReadAllBytes(filePath));
                }
            }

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