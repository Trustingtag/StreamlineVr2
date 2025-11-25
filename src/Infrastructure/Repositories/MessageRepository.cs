using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Interfaces;
using Projeto_Streamline.Infrastructure.Data;

namespace Projeto_Streamline.Infrastructure.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly ApplicationDbContext _context;

        public MessageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Message Add(Message message)
        {
            message.CreatedAt = DateTime.UtcNow;
            _context.Messages.Add(message);
            _context.SaveChanges();
            return message;
        }

        public List<Message> GetByComputerId(int computerId)
        {
            return _context.Messages
                .Where(m => m.ComputerId == computerId)
                .ToList();
        }

        public IEnumerable<Message> GetAll()
        {
            return _context.Messages
                .Include(m => m.Computer)
                .ToList();
        }

        public Message GetById(int id)
        {
            return _context.Messages
                .Include(m => m.Computer)
                .FirstOrDefault(m => m.Id == id);
        }

        public void Delete(int id)
        {
            var message = GetById(id);
            if (message != null)
            {
                _context.Messages.Remove(message);
                _context.SaveChanges();
            }
        }

        public Message Update(Message message)
        {
            _context.Messages.Update(message);
            _context.SaveChanges();
            return message;
        }
    }
}
