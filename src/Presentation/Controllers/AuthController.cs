using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Models;

namespace Projeto_Streamline.Presentation.Controllers
{
    public class AuthController : Controller
    {
        public AuthController()
        {
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
