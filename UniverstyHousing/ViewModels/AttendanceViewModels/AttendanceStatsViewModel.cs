namespace UniverstyHousing.ViewModels.AttendanceViewModels
{
    public class AttendanceStatsViewModel
    {
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public string BuildingName { get; set; }
        public string Period { get; set; }
    }
}
