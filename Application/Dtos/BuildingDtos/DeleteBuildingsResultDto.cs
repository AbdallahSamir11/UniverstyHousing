using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.BuildingDtos
{
    public class DeleteBuildingsResultDto
    {
        public List<string> DeletedBuildings { get; set; } = new();
        public List<string> FailedToDelete { get; set; } = new();
        public List<string> NotFoundBuildings { get; set; } = new();
    }
}
