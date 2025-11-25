using System;

namespace Projeto_Streamline.Core.Entities
{
    /// <summary>
    /// Represents a message entity associated with a computer
    /// </summary>
    public class Message
    {
        public int Id { get; set; }
        
        public int ComputerId { get; set; }
        
        public string Text { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Navigation property to Computer
        /// </summary>
        public virtual Computer Computer { get; set; }
    }
}
