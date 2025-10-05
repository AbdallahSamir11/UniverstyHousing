using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.StudentDtos
{
    public class RemoveStudentsFromRoomDto
    {
        public string BuildingName { get; set; } = null!;
        public int RoomNumber { get; set; }
        public List<string> NationalIds { get; set; } = new();
    }
}
