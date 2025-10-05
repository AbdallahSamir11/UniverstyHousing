namespace UniverstyHousing.ViewModels.RoomViewModels
{
    public class RoomViewModel
    {
        public string BuildingName { get; set; } = null!;
        public List<int> RoomNumbers { get; set; } = new();
        public int Capacity { get; set; }
    }
}
