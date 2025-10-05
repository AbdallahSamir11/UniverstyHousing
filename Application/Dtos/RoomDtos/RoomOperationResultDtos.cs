using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.RoomDtos
{
    public class RoomOperationResultDto
    {
        public string Message { get; set; } = string.Empty;
        public IEnumerable<int>? AddedRooms { get; set; }
        public IEnumerable<int>? UpdatedRooms { get; set; }
        public IEnumerable<int>? DeletedRooms { get; set; }
        public IEnumerable<string>? FailedRooms { get; set; }
        public IEnumerable<int>? NotFoundRooms { get; set; }
    }
}
