using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.RoomDtos
{
    public class RoomDto
    {
        public string BuildingName { get; set; } = string.Empty;
        public List<int> RoomNumbers { get; set; } = new();
        public int Capacity { get; set; }
    }
}
