using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.RoomDtos
{
    public class RoomResponseDto
    {
        public int RoomNumber { get; set; }
        public int RoomCapacity { get; set; }
        public string BuildingName { get; set; } = string.Empty;
        public int RemainingCapacity { get; set; }
    }
}
