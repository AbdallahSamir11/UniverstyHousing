using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.StudentDtos
{
    public class StudentResponseDto
    {

            public string FullName { get; set; }


            public string NationalIdOrPassportNumber { get; set; }



            public string StudentCode { get; set; }


            public DateOnly DateOfBirth { get; set; }


            public string BirthPlace { get; set; }


            public string Gender { get; set; }

            public string StudentTypeInArabic { get; set; }


            public string PlaceOfResidence { get; set; }


            public string Address { get; set; }


            public string FatherName { get; set; }


            public string FatherNationalId { get; set; }


            public string FatherJob { get; set; }


            public string FatherPhone { get; set; }


            public string GuardianName { get; set; }


            public string GuardianRelationship { get; set; }



            public string GuardianNationalId { get; set; }


            public string GuardianPhone { get; set; }

            public string SituationRelatedToTheParents { get; set; }



            public string College { get; set; }


            public string HousingType { get; set; }

            public bool HousingWithoutFood { get; set; }


            public bool TheFamilyIsOutside { get; set; }


            public bool PeopleWithSpecialNeeds { get; set; }


            public string HighSchoolDivision { get; set; }


            public double HighSchoolGPA { get; set; }


            public double HighSchoolPercentage { get; set; }

            public string RatingOfTheLastYear { get; set; }


            public int RatingPercentage { get; set; }

            public string HousingInPreviousYears { get; set; }



            public string PassportIssuingAuthority { get; set; }


            public string Country { get; set; }


            public string Nationality { get; set; }

            public string StudentType { get; set; }

            public string AcademicYear { get; set; }

            public bool IsAccepted { get; set; }

    }
}
