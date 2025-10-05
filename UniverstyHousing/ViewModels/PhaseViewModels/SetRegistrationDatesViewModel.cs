namespace UniverstyHousing.ViewModels.PhaseViewModels
{
    public class SetRegistrationDatesViewModel
    {
        public string PhaseName { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
