using System.Collections.Generic;
using Projeto_Streamline.Core.Entities;

namespace Projeto_Streamline.Core.Models
{
    /// <summary>
    /// ViewModel for creating messages
    /// </summary>
    public class CreateMessageViewModel
    {
        public int RoomId { get; set; }

        public List<Room> Rooms { get; set; }

        public int ComputerId { get; set; }

        public List<Computer> Computers { get; set; }

        public string MessageText { get; set; }
    }
}
