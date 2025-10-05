namespace UniverstyHousing.ViewModels.StudentViewModels
{
    public class RemoveStudentsFromRoomViewModel
    {
        public string BuildingName { get; set; } = null!;
        public int RoomNumber { get; set; }
        public List<string> NationalIds { get; set; } = new List<string>();
    }
}
