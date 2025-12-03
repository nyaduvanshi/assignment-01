using System.Diagnostics;
using FrontEndMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FrontEndMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClient;

        public HomeController(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            string token = HttpContext.Session.GetString("JWT_TOKEN");
            string role = HttpContext.Session.GetString("USER_ROLE");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");

            if (role == "Admin")
                return RedirectToAction("AdminDashboard");

            return RedirectToAction("UserDashboard");
        }

        public IActionResult AdminDashboard()
        {
            return View("Admin");
        }

        public IActionResult UserDashboard()
        {
            return View("User");
        }
    }
}
