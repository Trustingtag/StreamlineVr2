using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Models;

namespace Projeto_Streamline.Presentation.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IComputerRepository _computerRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IMessageRepository _messageRepository;

        public DashboardController(
            IComputerRepository computerRepository,
            IRoomRepository roomRepository,
            IMessageRepository messageRepository)
        {
            _computerRepository = computerRepository;
            _roomRepository = roomRepository;
            _messageRepository = messageRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var computers = _computerRepository.GetAll();
            return View(computers);
        }

        [HttpGet]
        public IActionResult List()
        {
            var computers = _computerRepository.GetAll();
            return View(computers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var rooms = _roomRepository.GetAll();
            var viewModel = new CreateMessageViewModel
            {
                Rooms = rooms,
                Computers = new List<Computer>()
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(CreateMessageViewModel model, string load)
        {
            if (!string.IsNullOrEmpty(load))
            {
                model.Rooms = _roomRepository.GetAll();
                model.Computers = model.RoomId != 0
                    ? _computerRepository.GetByRoomId(model.RoomId)
                    : new List<Computer>();
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.MessageText) && model.ComputerId != 0)
            {
                var message = new Message
                {
                    Text = model.MessageText,
                    ComputerId = model.ComputerId
                };
                _messageRepository.Add(message);
                return RedirectToAction("List");
            }

            model.Rooms = _roomRepository.GetAll();
            model.Computers = model.RoomId != 0
                ? _computerRepository.GetByRoomId(model.RoomId)
                : new List<Computer>();
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit()
        {
            var computers = _computerRepository.GetAll();
            return View(computers);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var computer = _computerRepository.GetById(id);
            if (computer == null)
                return NotFound();

            return View(computer);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _computerRepository.Delete(id);
            return RedirectToAction("Edit");
        }

        [HttpGet]
        public IActionResult Request(int roomId)
        {
            var rooms = _roomRepository.GetAll();
            var computers = roomId != 0 ? _computerRepository.GetByRoomId(roomId) : new List<Computer>();
            var viewModel = new CreateMessageViewModel
            {
                RoomId = roomId,
                Rooms = rooms,
                Computers = computers
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Request(CreateMessageViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.MessageText) && model.ComputerId != 0)
            {
                var message = new Message
                {
                    Text = model.MessageText,
                    ComputerId = model.ComputerId
                };
                _messageRepository.Add(message);
                return RedirectToAction("List");
            }

            model.Rooms = _roomRepository.GetAll();
            model.Computers = model.RoomId != 0 
                ? _computerRepository.GetByRoomId(model.RoomId) 
                : new List<Computer>();
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
