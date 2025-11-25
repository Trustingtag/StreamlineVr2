using System;
using System.Collections.Generic;

namespace Projeto_Streamline.Core.Entities
{
    /// <summary>
    /// Represents a computer entity in the system
    /// </summary>
    public class Computer
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        public int RoomId { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// Navigation property to Room
        /// </summary>
        public virtual Room Room { get; set; }
        
        /// <summary>
        /// Collection of messages associated with this computer
        /// </summary>
        public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
