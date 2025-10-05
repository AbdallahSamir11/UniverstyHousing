namespace UniverstyHousing.ViewModels.AttendanceViewModels
{
    public class AttendanceStatsSpecViewModel
    {
        public string Period { get; set; } = "weekly"; // weekly, monthly
        public string? BuildingName { get; set; }
    }
}
