using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Core.Models;

namespace Projeto_Streamline.Presentation.Controllers
{
    public class RoomsController : Controller
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IComputerRepository _computerRepository;

        public RoomsController(IRoomRepository roomRepository, IComputerRepository computerRepository)
        {
            _roomRepository = roomRepository;
            _computerRepository = computerRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult List()
        {
            var computers = _computerRepository.GetAll();
            return View("~/Views/Dashboard/List.cshtml", computers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Core.Entities.Room room)
        {
            _roomRepository.Add(room);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete()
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
