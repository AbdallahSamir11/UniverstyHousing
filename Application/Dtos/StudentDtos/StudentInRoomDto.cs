using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.StudentDtos
{
    public class StudentInRoomDto
    {
        public string FullName { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public string College { get; set; } = null!;
    }
}
