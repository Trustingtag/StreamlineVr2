using System;
using System.Collections.Generic;
using Projeto_Streamline.Core.Entities;

namespace Projeto_Streamline.Core.Interfaces
{
    /// <summary>
    /// Interface for Room repository operations
    /// </summary>
    public interface IRoomRepository
    {
        Room Add(Room room);
        
        List<Computer> GetAllComputers();
        
        List<Room> GetAll();
        
        Room GetById(int id);
        
        void Delete(int id);
        
        Room Update(Room room);
    }
}
