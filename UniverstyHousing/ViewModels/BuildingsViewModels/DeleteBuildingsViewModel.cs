using System.ComponentModel.DataAnnotations;

namespace UniverstyHousing.ViewModels.BuildingsViewModels
{
    public class DeleteBuildingsViewModel
    {
        [Required]
        public List<string> BuildingNames { get; set; } = new();
    }
}
