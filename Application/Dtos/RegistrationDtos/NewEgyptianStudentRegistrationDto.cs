using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.RegistrationDtos
{
    public class NewEgyptianStudentRegistrationDto
    {
          

            [Required]
            [RegularExpression(@"^(\b\w+\b\s){3}\b\w+\b$", ErrorMessage = "Full name must consist of exactly four words.")]
            public string FullName { get; set; }
           

            [Required]
            [StringLength(14, MinimumLength = 14, ErrorMessage = "NationalId must be exactly 14 digits.")]
            [RegularExpression(@"^\d{14}$", ErrorMessage = "NationalId must contain only numbers.")]
            public string NationalId { get; set; }

            [Required]
            public string StudentCode { get; set; }

            [Required]
            public DateOnly DateOfBirth { get; set; }

            [Required]
            public string BirthPlace { get; set; }

            [Required(ErrorMessage = "Gender is required.")]
            [RegularExpression("^(?i)(Male|Female)$", ErrorMessage = "Gender must be 'Male' or 'Female' only.")]
            public string Gender { get; set; }

            [Required]
            public string PlaceOfResidence { get; set; }

            [Required]
            public string Address { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [Phone]
            public string Phone { get; set; }


            [Required]
            public string FatherName { get; set; }

            [Required]
            [StringLength(14, MinimumLength = 14, ErrorMessage = "FatherNationalId must be exactly 14 digits.")]
            [RegularExpression(@"^\d{14}$", ErrorMessage = "FatherNationalId must contain only numbers.")]
            public string FatherNationalId { get; set; }

            [Required]
            public string FatherJob { get; set; }

            [Required]
            [Phone]
            public string FatherPhone { get; set; }

            [Required]
            public string GuardianName { get; set; }

            [Required]
            public string GuardianRelationship { get; set; }

            [Required]
            [StringLength(14, MinimumLength = 14, ErrorMessage = "GuardianNationalId must be exactly 14 digits.")]
            [RegularExpression(@"^\d{14}$", ErrorMessage = "GuardianNationalId must contain only numbers.")]
            public string GuardianNationalId { get; set; }

            [Required]
            [Phone]
            public string GuardianPhone { get; set; }

            public string SituationRelatedToTheParents { get; set; }

            public string College { get; set; }

            public string HousingType { get; set; }

            public bool HousingWithoutFood { get; set; }

            [Required]
            public bool TheFamilyIsOutside { get; set; }

            [Required]
            public bool PeopleWithSpecialNeeds { get; set; }

            [Required]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
            [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
            public string Password { get; set; }

            [Required]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            public string HighSchoolDivision { get; set; }

            public bool HighSchoolFromAbroad { get; set; }

            [Required]
            [Range(0, 650, ErrorMessage = "HighSchoolGPA must be between 0 and 650.")]
            public double HighSchoolGPA { get; set; }

            [Required]
            [Range(0, 100, ErrorMessage = "HighSchoolPercentage must be between 0 and 100.")]
            public double HighSchoolPercentage { get; set; }
            public IFormFile Image { get; set; }




    }
}
