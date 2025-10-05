using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.AttendanceDtos
{
    public class AttendanceStatsSpecDto
    {
        public string? BuildingName { get; set; }
        public string Period { get; set; } = "daily"; // daily, weekly, monthly
    }
}

