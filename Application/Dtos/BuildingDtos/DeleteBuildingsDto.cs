using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.BuildingDtos
{
    public class DeleteBuildingsDto
    {
        public List<string> BuildingNames { get; set; } = new();
    }
}
