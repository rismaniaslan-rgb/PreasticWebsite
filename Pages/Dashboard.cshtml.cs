using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PreasticWeb.Authorization;
using PreasticWeb.Models;

namespace PreasticWeb.Pages
{
    [RequireRole]
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public User? CurrentUser { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is logged in
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToPage("/Login");
            }

            if (!int.TryParse(userIdStr, out int userId))
            {
                HttpContext.Session.Clear();
                return RedirectToPage("/Login");
            }

            // Fetch user from database
            CurrentUser = await _context.Users.FindAsync(userId);

            if (CurrentUser == null)
            {
                HttpContext.Session.Clear();
                return RedirectToPage("/Login");
            }

            return Page();
        }
    }
}