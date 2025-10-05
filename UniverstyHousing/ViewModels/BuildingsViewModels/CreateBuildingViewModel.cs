using System.ComponentModel.DataAnnotations;

namespace UniverstyHousing.ViewModels.BuildingsViewModels
{
    public class CreateBuildingViewModel
    {
        [Required]
        public List<string> BuildingNames { get; set; } = new();
    }
}
