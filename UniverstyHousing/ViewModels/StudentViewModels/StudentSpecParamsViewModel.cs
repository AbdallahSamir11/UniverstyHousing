namespace UniverstyHousing.ViewModels.StudentViewModels
{
    public class StudentSpecParamsViewModel
    {
        public int PageIndex { get; set; } = 1;
        public int Pagesize { get; set; } = 10;
        public string? Name { get; set; }
        public string? RatingOfTheLastYear { get; set; }
        public string? NationalIdOrPassportNumber { get; set; }
        public string? Type { get; set; }
        public string? PlaceOfResidence { get; set; }
        public string? College { get; set; }
        public string? AcademicYear { get; set; }
        public bool? IsAccepted { get; set; }
    }
}
