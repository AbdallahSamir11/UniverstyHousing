using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.BuildingDtos
{
    public class CreateBuildingDto
    {
        [Required(ErrorMessage = "قائمة أسماء المباني مطلوبة.")]
        public List<string> BuildingNames { get; set; } = new();
    }
}
