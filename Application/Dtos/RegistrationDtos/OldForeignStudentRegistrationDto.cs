using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.RegistrationDtos
{
    public class OldForeignStudentRegistrationDto 
    {
       
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^(\b\w+\b\s){3}\b\w+\b$", ErrorMessage = "Full name must consist of exactly four words.")]
        public string FullName { get; set; }


        [Required(ErrorMessage = "Student Code is required.")]
        [StringLength(20, ErrorMessage = "Student Code must not exceed 20 characters.")]
        public string StudentId { get; set; } // Renamed from StudentCode

        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateOnly BirthDate { get; set; } // Renamed from DateOfBirth

        [Required(ErrorMessage = "Birthplace is required.")]
        [StringLength(50, ErrorMessage = "Birthplace must not exceed 50 characters.")]
        public string PlaceOfBirth { get; set; } // Renamed from BirthPlace

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression("^(?i)(Male|Female)$", ErrorMessage = "Gender must be 'Male' or 'Female' only.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PhoneNumber { get; set; } // Renamed from Phone

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; } // Renamed from Email

        [Required(ErrorMessage = "Place of Residence is required.")]
        [StringLength(100, ErrorMessage = "Place of Residence must not exceed 100 characters.")]
        public string Residence { get; set; } // Renamed from PlaceOfResidence

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, ErrorMessage = "Address must not exceed 200 characters.")]
        public string ResidentialAddress { get; set; } // Renamed from Address

        [Required(ErrorMessage = "College is required.")]
        [StringLength(100, ErrorMessage = "College must not exceed 100 characters.")]
        public string CollegeName { get; set; } // Renamed from College

        [Required(ErrorMessage = "Housing Type is required.")]
        [StringLength(50, ErrorMessage = "Housing Type must not exceed 50 characters.")]
        public string AccommodationType { get; set; } // Renamed from HousingType

        public bool IsHousingWithoutFood { get; set; } // Renamed from HousingWithoutFood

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
        public string IssuingAuthority { get; set; } // Renamed from PassportIssuingAuthority

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(50, ErrorMessage = "Country must not exceed 50 characters.")]
        public string CountryOfResidence { get; set; } // Renamed from Country

        [Required(ErrorMessage = "Nationality is required.")]
        [StringLength(50, ErrorMessage = "Nationality must not exceed 50 characters.")]
        public string Nationality { get; set; }

        [StringLength(50, ErrorMessage = "Rating of the Last Year must not exceed 50 characters.")]
        public string LastYearRating { get; set; } // Renamed from RatingOfTheLastYear

        [Range(1, 100, ErrorMessage = "The Rating Percentage must be between 1 and 100.")]
        public double LastYearRatingPercentage { get; set; } // Renamed from RatingPercentage

        [StringLength(200, ErrorMessage = "Housing in Previous Years must not exceed 200 characters.")]
        public string PreviousHousingDetails { get; set; } // Renamed from HousingInPreviousYears

        public string AcademicYear { get; set; }

        public IFormFile Image { get; set; }



    }
}
