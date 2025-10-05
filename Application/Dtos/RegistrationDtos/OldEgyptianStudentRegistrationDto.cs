using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.RegistrationDtos
{
    public class OldEgyptianStudentRegistrationDto
    {
        [RegularExpression(@"^(\b\w+\b\s){3}\b\w+\b$", ErrorMessage = "Full name must consist of exactly four words.")]
        public string FullName { get; set; }


        [Required]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "NationalId must be exactly 14 digits.")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "NationalId must contain only numbers.")]
        public string NationalId { get; set; }
        public string StudentCode { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string BirthPlace { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression("^(?i)(Male|Female)$", ErrorMessage = "Gender must be 'Male' or 'Female' only.")]
        public string Gender { get; set; }
        public string PlaceOfResidence { get; set; }
        public string Address { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        public string FatherName { get; set; }
        [Required]
        [StringLength(14, MinimumLength = 14, ErrorMessage = "FatherNationalId must be exactly 14 digits.")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "FatherNationalId must contain only numbers.")]
        public string FatherNationalId { get; set; }
        public string FatherJob { get; set; }
        [Phone]
        public string FatherPhone { get; set; }
        public string GuardianName { get; set; }
        public string GuardianRelationship { get; set; }
        public string GuardianNationalId { get; set; }
        [Phone]
        public string GuardianPhone { get; set; }
        public string SituationRelatedToTheParents { get; set; }
        public string College { get; set; }
        public string HousingType { get; set; }
        public bool HousingWithoutFood { get; set; }
        public bool TheFamilyIsOutside { get; set; }
        public bool PeopleWithSpecialNeeds { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        public string RatingOfTheLastYear { get; set; }

        [Range(1, 100, ErrorMessage = "The Rating Percentage must be between 1 and 100.")]
        public double RatingPercentage { get; set; }
        public string HousingInPreviousYears { get; set; }

        public string AcademicYear { get; set; }

        public IFormFile Image { get; set; }
    }
}
