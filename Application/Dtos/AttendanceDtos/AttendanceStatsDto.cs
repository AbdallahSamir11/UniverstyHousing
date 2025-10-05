using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.AttendanceDtos
{
    public class AttendanceStatsDto
    {
        public string BuildingName { get; set; } = null!;
        public string Period { get; set; } = null!;
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
    }
}
