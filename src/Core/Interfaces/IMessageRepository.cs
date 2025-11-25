using System;
using System.Collections.Generic;
using Projeto_Streamline.Core.Entities;

namespace Projeto_Streamline.Core.Interfaces
{
    /// <summary>
    /// Interface for Message repository operations
    /// </summary>
    public interface IMessageRepository
    {
        Message Add(Message message);
        
        List<Message> GetByComputerId(int computerId);
        
        IEnumerable<Message> GetAll();
        
        Message GetById(int id);
        
        void Delete(int id);
        
        Message Update(Message message);
    }
}
