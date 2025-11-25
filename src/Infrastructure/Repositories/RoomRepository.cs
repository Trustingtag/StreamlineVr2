using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Infrastructure.Data;

namespace Projeto_Streamline.Infrastructure.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Room Add(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
            return room;
        }

        public List<Computer> GetAllComputers()
        {
            return _context.Computers.ToList();
        }

        public List<Room> GetAll()
        {
            return _context.Rooms
                .Include(r => r.Computers)
                .ToList();
        }

        public Room GetById(int id)
        {
            return _context.Rooms
                .Include(r => r.Computers)
                .FirstOrDefault(r => r.Id == id);
        }

        public void Delete(int id)
        {
            var room = GetById(id);
            if (room != null)
            {
                _context.Rooms.Remove(room);
                _context.SaveChanges();
            }
        }

        public Room Update(Room room)
        {
            _context.Rooms.Update(room);
            _context.SaveChanges();
            return room;
        }
    }
}
