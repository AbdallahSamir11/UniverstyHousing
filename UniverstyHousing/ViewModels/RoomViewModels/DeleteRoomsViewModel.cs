namespace UniverstyHousing.ViewModels.RoomViewModels
{
    public class DeleteRoomsViewModel
    {
        public string BuildingName { get; set; } = null!;
        public List<int> RoomNumbers { get; set; } = new();
    }
}
