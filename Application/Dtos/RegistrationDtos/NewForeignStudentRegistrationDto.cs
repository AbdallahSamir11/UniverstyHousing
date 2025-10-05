using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.RegistrationDtos
{
    public class NewForeignStudentRegistrationDto
    {

        [RegularExpression(@"^(\b\w+\b\s){3}\b\w+\b$", ErrorMessage = "Full name must consist of exactly four words.")]
        public string FullName { get; set; }


        [Required(ErrorMessage = "Student Code is required.")]
        [StringLength(20, ErrorMessage = "Student Code must not exceed 20 characters.")]
        public string StudentCode { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Birthplace is required.")]
        [StringLength(50, ErrorMessage = "Birthplace must not exceed 50 characters.")]
        public string BirthPlace { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression("^(?i)(Male|Female)$", ErrorMessage = "Gender must be 'Male' or 'Female' only.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Place of Residence is required.")]
        [StringLength(100, ErrorMessage = "Place of Residence must not exceed 100 characters.")]
        public string PlaceOfResidence { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address must not exceed 200 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "College name is required.")]
        [StringLength(100, ErrorMessage = "College name must not exceed 100 characters.")]
        public string College { get; set; }

        [Required(ErrorMessage = "Housing Type is required.")]
        [StringLength(50, ErrorMessage = "Housing Type must not exceed 50 characters.")]
        public string HousingType { get; set; }

        public bool HousingWithoutFood { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Passport Number is required.")]
        [RegularExpression("^[A-Za-z0-9]{6,9}$", ErrorMessage = "Passport Number must be alphanumeric and between 6 to 9 characters.")]
        public string PassportNumber { get; set; }


        [Required(ErrorMessage = "Passport Issuing Authority is required.")]
        [StringLength(50, ErrorMessage = "Passport Issuing Authority must not exceed 50 characters.")]
        public string PassportIssuingAuthority { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(50, ErrorMessage = "Country must not exceed 50 characters.")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Nationality is required.")]
        [StringLength(50, ErrorMessage = "Nationality must not exceed 50 characters.")]
        public string Nationality { get; set; }

        [Required(ErrorMessage = "High School Division is required.")]
        [StringLength(50, ErrorMessage = "High School Division must not exceed 50 characters.")]
        public string HighSchoolDivision { get; set; }

        [Range(1, 1000, ErrorMessage = "The High School GPA must be between 1 and 1000.")]
        public double HighSchoolGPA { get; set; }

        [Range(1, 100, ErrorMessage = "The High School Percentage must be between 1 and 100.")]
        public double HighSchoolPercentage { get; set; }

        public IFormFile Image { get; set; }

    }
}
