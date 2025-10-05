namespace UniverstyHousing.ViewModels.BuildingsViewModels
{
    public class DeleteBuildingsResultViewModel
    {
        public List<string> DeletedBuildings { get; set; } = new();
        public List<string> FailedToDelete { get; set; } = new();
        public List<string> NotFoundBuildings { get; set; } = new();
    }
}
