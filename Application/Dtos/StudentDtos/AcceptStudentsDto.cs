using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.StudentDtos
{
    public class AcceptStudentsDto
    {
        public List<string> NationalIds { get; set; } = new();
        public string AdminName { get; set; } = null!;
    }
}
