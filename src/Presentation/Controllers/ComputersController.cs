using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Models;

namespace Projeto_Streamline.Presentation.Controllers
{
    public class ComputersController : Controller
    {
        private readonly IComputerRepository _computerRepository;
        private readonly IRoomRepository _roomRepository;

        public ComputersController(IComputerRepository computerRepository, IRoomRepository roomRepository)
        {
            _computerRepository = computerRepository;
            _roomRepository = roomRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new CreateComputerViewModel
            {
                Computer = new Computer(),
                Rooms = _roomRepository.GetAll()
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(CreateComputerViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.NewRoomNumber))
            {
                var newRoom = new Room { RoomNumber = model.NewRoomNumber };
                _roomRepository.Add(newRoom);
                model.SelectedRoomId = newRoom.Id;
            }

            int roomId = (model.SelectedRoomId != 0) ? model.SelectedRoomId : 0;
            var computersInRoom = _computerRepository.GetByRoomId(roomId)?.Count ?? 0;

            if (computersInRoom >= 5)
            {
                ModelState.AddModelError("", "Esta sala já possui o limite de 5 computadores.");
                model.Rooms = _roomRepository.GetAll();
                return View(model);
            }

            if (roomId != 0)
            {
                var computer = model.Computer;
                computer.RoomId = roomId;
                _computerRepository.Add(computer);
            }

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
