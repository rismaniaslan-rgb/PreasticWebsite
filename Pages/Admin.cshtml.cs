using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Models;
using PreasticWeb.Authorization;

namespace PreasticWeb.Pages
{
    [RequireRole("Admin")]   // ← Only admins can access
    public class AdminModel : PageModel
    {
        private readonly AppDbContext _context;

        public AdminModel(AppDbContext context)
        {
            _context = context;
        }

        // ===== BINDING PROPERTIES =====
        [BindProperty]
        [Required(ErrorMessage = "لطفاً قیمت PLA را وارد کنید")]
        [Range(100000, 10000000, ErrorMessage = "قیمت باید بین ۱۰۰,۰۰۰ و ۱۰,۰۰۰,۰۰۰ ریال باشد")]
        public int PLAPrice { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً هزینه راه‌اندازی PLA را وارد کنید")]
        [Range(10000, 1000000, ErrorMessage = "هزینه باید بین ۱۰,۰۰۰ و ۱,۰۰۰,۰۰۰ ریال باشد")]
        public int PLASetupFee { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً قیمت ABS را وارد کنید")]
        [Range(100000, 10000000)]
        public int ABSPrice { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً هزینه راه‌اندازی ABS را وارد کنید")]
        [Range(10000, 1000000)]
        public int ABSSetupFee { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً قیمت PETG را وارد کنید")]
        [Range(100000, 10000000)]
        public int PETGPrice { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً هزینه راه‌اندازی PETG را وارد کنید")]
        [Range(10000, 1000000)]
        public int PETGSetupFee { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً قیمت نایلون را وارد کنید")]
        [Range(100000, 10000000)]
        public int NylonPrice { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً هزینه راه‌اندازی نایلون را وارد کنید")]
        [Range(10000, 1000000)]
        public int NylonSetupFee { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً نرخ هر ساعت را وارد کنید")]
        [Range(10000, 500000)]
        public int HourlyRate { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "لطفاً درصد سود را وارد کنید")]
        [Range(0, 100)]
        public int FilamentMarkup { get; set; }

        public DateTime? LastUpdated { get; set; }

        // ============================================
        // ON GET
        // ============================================
        public async Task<IActionResult> OnGetAsync()
        {
            var settings = await _context.SiteSettings.FindAsync(1);
            if (settings == null) return Page();

            PLAPrice = settings.PLAPrice;
            PLASetupFee = settings.PLASetupFee;
            ABSPrice = settings.ABSPrice;
            ABSSetupFee = settings.ABSSetupFee;
            PETGPrice = settings.PETGPrice;
            PETGSetupFee = settings.PETGSetupFee;
            NylonPrice = settings.NylonPrice;
            NylonSetupFee = settings.NylonSetupFee;
            HourlyRate = settings.HourlyRate;
            FilamentMarkup = settings.FilamentMarkup;
            LastUpdated = settings.LastUpdated;

            return Page();
        }

        // ============================================
        // ON POST
        // ============================================
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var settings = await _context.SiteSettings.FindAsync(1);
            if (settings == null)
            {
                settings = new SiteSettings { Id = 1 };
                _context.SiteSettings.Add(settings);
            }

            settings.PLAPrice = PLAPrice;
            settings.PLASetupFee = PLASetupFee;
            settings.ABSPrice = ABSPrice;
            settings.ABSSetupFee = ABSSetupFee;
            settings.PETGPrice = PETGPrice;
            settings.PETGSetupFee = PETGSetupFee;
            settings.NylonPrice = NylonPrice;
            settings.NylonSetupFee = NylonSetupFee;
            settings.HourlyRate = HourlyRate;
            settings.FilamentMarkup = FilamentMarkup;
            settings.LastUpdated = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "قیمت‌ها با موفقیت ذخیره شدند.";
            return RedirectToPage();
        }
    }
}