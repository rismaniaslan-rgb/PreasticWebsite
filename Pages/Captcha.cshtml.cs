using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PreasticWeb.Helpers;

namespace PreasticWeb.Pages
{
    public class CaptchaModel : PageModel
    {
        private readonly CaptchaService _captchaService;

        public CaptchaModel(CaptchaService captchaService)
        {
            _captchaService = captchaService;
        }

        public IActionResult OnGetRefresh()
        {
            var challenge = _captchaService.Generate();
            return new JsonResult(new
            {
                question = challenge.Question,
                id = challenge.Id
            });
        }
    }
}