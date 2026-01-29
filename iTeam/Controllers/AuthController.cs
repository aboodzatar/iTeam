using iTeam.Models.Auth;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class AuthController : Controller
{
    private readonly HttpClient _httpClient;

    public AuthController()
    {
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:7036/api/")
        };
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Password != model.ConfirmPassword)
        {
            TempData["Error"] = "Passwords do not match.";
            return View(model);
        }

        var apiModel = new
        {
            fullName = model.FullName,
            username = model.Username,
            password = model.Password
        };

        var response = await _httpClient.PostAsJsonAsync("Account/register", apiModel);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        TempData["Error"] = "Registration failed. Please check your input.";
        return View(model);
    }


    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await _httpClient.PostAsJsonAsync("Account/login", model);
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<LoginResponse>(json);
            var token = result?.Token?.Result;

            if (!string.IsNullOrEmpty(token))
            {
                HttpContext.Response.Cookies.Append("JWTToken", token, new CookieOptions
                {
                    HttpOnly = true, // Prevents access via JavaScript (secure against XSS)
                    Secure = true,   // Only send over HTTPS
                    SameSite = SameSiteMode.Strict, // Prevents CSRF
                    Expires = DateTimeOffset.UtcNow.AddHours(1)
                }); return RedirectToAction("Index", "Home");
            }
        }

        TempData["Error"] = "Invalid login attempt.";
        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        // Remove the JWT token cookie
        Response.Cookies.Delete("JWTToken");

        // Optionally clear any session data
        HttpContext.Session.Clear();

        // Redirect to login page
        return RedirectToAction("Login");
    }

}
