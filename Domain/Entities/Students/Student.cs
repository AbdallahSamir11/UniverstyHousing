using Domain.Entities.Students.EgyptianStudents;
using Domain.Entities.Students.ForeignStudents;
using UniHousing.Core.Entities;


namespace Domain.Entities.Students
{
    public abstract class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string NationalIdOrPassportNumber { get; set; } = null!;
        public string StudentCode { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public string BirthPlace { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string PlaceOfResidence { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string College { get; set; } = null!;
        public string HousingType { get; set; } = null!;
        public bool HousingWithoutFood { get; set; } 
        public string? AcademicYear { get; set; } 
        public string Discriminator { get; private set; } = null!;

        private string? _ratingOfTheLastYear;
        public string? RatingOfTheLastYear
        {
            get
            {
                // إرجاع القيمة فقط للطلاب القدامى
                if (this is OldEgyptianStudent || this is OldForeignStudent)
                    return _ratingOfTheLastYear;
                return null;
            }
            set
            {
                // السماح بتحديد القيمة فقط إذا كان الطالب قديمًا
                if (this is OldEgyptianStudent || this is OldForeignStudent)
                    _ratingOfTheLastYear = value;
                else
                    _ratingOfTheLastYear = null;
            }
        }

        public string Image { get; set; } = null! ;

        public bool IsAccepted => AcceptedStudent != null;
        public AcceptedStudent? AcceptedStudent { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int PhaseId { get; set; }
        public Phase Phase { get; set; }

        public ICollection<StudentLeave> StudentLeaves { get; set; } = new List<StudentLeave>();

        public int? RoomId { get; set; }
        public Room Room { get; set; } = null!;

    }
}
