using DocShare.Models;
using DocShare.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace DocShare.Controllers
{
    [Route("[controller]/[action]")]

    public class AccountController : Controller
    {
        private readonly IAdAuthService _ad;
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public AccountController(IAdAuthService ad, IHttpClientFactory httpFactory, IConfiguration config)
        {
            _ad = ad;
            _httpFactory = httpFactory;
            _config = config;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["SiteKey"] = _config["ReCaptcha:SiteKey"];
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("LoginPolicy")] // rate limit sadece login için
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            // reCAPTCHA server-side doğrulama
            var recaptchaSecret = _config["ReCaptcha:SecretKey"];
            //if (!string.IsNullOrEmpty(recaptchaSecret))
            //{
            //    var client = _httpFactory.CreateClient();
            //    var resp = await client.PostAsJsonAsync("https://www.google.com/recaptcha/api/siteverify",
            //        new { secret = recaptchaSecret, response = model.RecaptchaToken });

            //    var result = await resp.Content.ReadFromJsonAsync<ReCaptchaResponse>();
            //    if (result == null || !result.Success || result.Score < 0.3)
            //    {
            //        ModelState.AddModelError(string.Empty, "reCAPTCHA doğrulaması başarısız.");
            //        return View(model);
            //    }
            //}

            if (_ad.ValidateCredentials(model.Username, model.Password))
            {
                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Username)
            };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                    new AuthenticationProperties { IsPersistent = model.RememberMe });

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
                return RedirectToAction("Index", "Documents");
            }

            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya parola hatalı.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }

    public class ReCaptchaResponse
    {
        public bool Success { get; set; }
        public double Score { get; set; }
        public string Action { get; set; }
        public string[] ErrorCodes { get; set; }
    }
}