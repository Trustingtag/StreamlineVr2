using System.Collections.Generic;
using Projeto_Streamline.Core.Entities;

namespace Projeto_Streamline.Core.Models
{
    /// <summary>
    /// ViewModel for creating or managing computers and rooms
    /// </summary>
    public class CreateComputerViewModel
    {
        public string NewRoomNumber { get; set; }

        public Computer Computer { get; set; }

        public List<Room> Rooms { get; set; }

        public int SelectedRoomId { get; set; }
    }
}
