using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Infrastructure.Data;

namespace Projeto_Streamline.Infrastructure.Repositories
{
    public class ComputerRepository : IComputerRepository
    {
        private readonly ApplicationDbContext _context;

        public ComputerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Computer Add(Computer computer)
        {
            computer.CreatedAt = DateTime.UtcNow;
            _context.Computers.Add(computer);
            _context.SaveChanges();
            return computer;
        }

        public List<Computer> GetByRoomId(int roomId)
        {
            return _context.Computers
                .Where(c => c.RoomId == roomId)
                .Include(c => c.Messages)
                .ToList();
        }

        public IEnumerable<Computer> GetAll()
        {
            return _context.Computers
                .Include(c => c.Messages)
                .ToList();
        }

        public Computer GetById(int id)
        {
            return _context.Computers
                .Include(c => c.Messages)
                .FirstOrDefault(c => c.Id == id);
        }

        public void Delete(int id)
        {
            var computer = GetById(id);
            if (computer != null)
            {
                _context.Computers.Remove(computer);
                _context.SaveChanges();
            }
        }

        public Computer Update(Computer computer)
        {
            _context.Computers.Update(computer);
            _context.SaveChanges();
            return computer;
        }
    }
}
