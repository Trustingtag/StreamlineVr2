using System;
using System.Collections.Generic;

namespace Projeto_Streamline.Core.Entities
{
    /// <summary>
    /// Represents a room/sala entity in the system
    /// </summary>
    public class Room
    {
        public int Id { get; set; }
        
        public string RoomNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// Collection of computers in this room
        /// </summary>
        public virtual ICollection<Computer> Computers { get; set; } = new List<Computer>();
    }
}
