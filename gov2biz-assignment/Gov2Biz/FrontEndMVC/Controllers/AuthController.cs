using FrontEndMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace FrontEndMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClient;

        public AuthController(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var client = _httpClient.CreateClient();

            // Convert to JSON
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // ⭐ CALL YOUR AUTH API THROUGH GATEWAY
            var response = await client.PostAsync("https://localhost:7143/api/auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            var result = await response.Content.ReadAsStringAsync();

            // ⭐ EXTRACT TOKEN
            dynamic data = JsonConvert.DeserializeObject(result);
            string token = data.token;

            string role = data.role;
            HttpContext.Session.SetString("USER_ROLE", role);

            // ⭐ STORE TOKEN IN SESSION
            HttpContext.Session.SetString("JWT_TOKEN", token);

            // Redirect to dashboard
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            // Remove JWT token from session
            HttpContext.Session.Remove("JWT_TOKEN");

            // Redirect to login page
            return RedirectToAction("Login", "Auth");
        }
    }
}