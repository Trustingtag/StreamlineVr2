using System;
using System.Collections.Generic;
using Projeto_Streamline.Core.Entities;

namespace Projeto_Streamline.Core.Interfaces
{
    /// <summary>
    /// Interface for Computer repository operations
    /// </summary>
    public interface IComputerRepository
    {
        Computer Add(Computer computer);
        
        List<Computer> GetByRoomId(int roomId);
        
        IEnumerable<Computer> GetAll();
        
        Computer GetById(int id);
        
        void Delete(int id);
        
        Computer Update(Computer computer);
    }
}
