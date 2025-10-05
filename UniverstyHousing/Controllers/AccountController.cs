using Application.Dtos.PhaseDtos;
using Application.Dtos.RegistrationDtos;
using AutoMapper;
using Azure.Core;
using Domain.Entities.Students.EgyptianStudents;
using Domain.Entities.Students.ForeignStudents;
using Domain.Entities;
using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Authentication;
using Microsoft.EntityFrameworkCore;

namespace UniverstyHousing.Controllers
{
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAuthService _authservice;
        private readonly IConfiguration _configuration;
        private readonly AppIdentityDbContext _dbContext;
        private readonly IMapper _mapper;

        public AccountController(UserManager<ApplicationUser> userManager, IConfiguration configuration, AppIdentityDbContext dbContext, SignInManager<ApplicationUser> signInManager, IAuthService authservice, IMapper mapper)
        {
            _userManager = userManager;
            _configuration = configuration;
            _dbContext = dbContext;
            _signInManager = signInManager;
            _authservice = authservice;
            _authservice = authservice;
            _mapper = mapper;
        }

        [HttpPost("register/NewEgyptianStudent")]
        public async Task<IActionResult> RegisterNewEgyptionStudent([FromForm] NewEgyptianStudentRegistrationDto model)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var ExistingPhase = await _dbContext.Phases.FirstOrDefaultAsync(p => p.IsOpened == true);

                if (ExistingPhase == null)
                {
                    return BadRequest(new { message = "التقديم مغلق حالياً" });
                }


                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (model.Password != model.ConfirmPassword)
                    return BadRequest("كلمة السر غير متطابقة");

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "هذا الإيميل موجود مسبقاً في النظام" });
                }

                // Step 1: Create the ApplicationUser
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.Phone
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }

                bool exists = await _dbContext.Students
                             .AnyAsync(s => s.NationalIdOrPassportNumber == model.NationalId);

                if (exists)
                {
                    return BadRequest(new { message = "الرقم القومي موجود بالفعل" });
                }
                //  حفظ الصورة
                string? imagePath = null;
                if (model.Image != null && model.Image.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "students");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(stream);
                    }

                    imagePath = $"/images/students/{fileName}";
                }

                var student = new NewEgyptianStudent()
                {
                    FullName = model.FullName,
                    NationalIdOrPassportNumber = model.NationalId,
                    StudentCode = model.StudentCode,
                    DateOfBirth = model.DateOfBirth,
                    BirthPlace = model.BirthPlace,
                    Gender = model.Gender,
                    PlaceOfResidence = model.PlaceOfResidence,
                    Address = model.Address,
                    FatherName = model.FatherName,
                    FatherNationalId = model.FatherNationalId,
                    FatherJob = model.FatherJob,
                    FatherPhone = model.FatherPhone,
                    GuardianName = model.GuardianPhone,
                    GuardianRelationship = model.GuardianRelationship,
                    GuardianNationalId = model.GuardianNationalId,
                    GuardianPhone = model.GuardianPhone,
                    SituationRelatedToTheParents = model.SituationRelatedToTheParents,
                    College = model.College,
                    HousingType = model.HousingType,
                    HousingWithoutFood = model.HousingWithoutFood,
                    TheFamilyIsOutside = model.TheFamilyIsOutside,
                    PeopleWithSpecialNeeds = model.PeopleWithSpecialNeeds,
                    HighSchoolDivision = model.HighSchoolDivision,
                    HighSchoolFromAbroad = model.HighSchoolFromAbroad,
                    HighSchoolGPA = model.HighSchoolGPA,
                    HighSchoolPercentage = model.HighSchoolPercentage,
                    AcademicYear = null,
                    UserId = user.Id,
                    PhaseId = ExistingPhase.Id,
                    Image = imagePath
                };


                _dbContext.Students.Add(student);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { Message = "تم تسجيل الطالب بنجاح" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "An error occurred while registering the student.", error = ex.Message });
            }
        }

        [HttpPost("register/OldEgyptianStudent")]
        public async Task<IActionResult> RegisterOldEgyptionStudent([FromForm] OldEgyptianStudentRegistrationDto model)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var ExistingPhase = await _dbContext.Phases.FirstOrDefaultAsync(p => p.IsOpened == true);

                if (ExistingPhase == null)
                {
                    return BadRequest(new { message = "التقديم مغلق حالياً" });
                }


                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (model.Password != model.ConfirmPassword)
                    return BadRequest("كلمة السر غير متطابقة");

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "هذا الإيميل موجود مسبقاً في النظام" });
                }


                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.Phone
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }

                bool exists = await _dbContext.Students
                         .AnyAsync(s => s.NationalIdOrPassportNumber == model.NationalId);

                if (exists)
                {
                    return BadRequest(new { message = "الرقم القومي موجود مسبقاَ" });
                }

                //  حفظ الصورة
                string? imagePath = null;
                if (model.Image != null && model.Image.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "students");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(stream);
                    }

                    imagePath = $"/images/students/{fileName}";
                }


                var Student = new OldEgyptianStudent()
                {
                    FullName = model.FullName,
                    NationalIdOrPassportNumber = model.NationalId,
                    StudentCode = model.StudentCode,
                    DateOfBirth = model.DateOfBirth,
                    BirthPlace = model.BirthPlace,
                    Gender = model.Gender,
                    PlaceOfResidence = model.PlaceOfResidence,
                    Address = model.Address,
                    FatherName = model.FatherName,
                    FatherNationalId = model.FatherNationalId,
                    FatherJob = model.FatherJob,
                    FatherPhone = model.FatherPhone,
                    GuardianName = model.GuardianPhone,
                    GuardianRelationship = model.GuardianRelationship,
                    GuardianNationalId = model.GuardianNationalId,
                    GuardianPhone = model.GuardianPhone,
                    SituationRelatedToTheParents = model.SituationRelatedToTheParents,
                    College = model.College,
                    HousingType = model.HousingType,
                    HousingWithoutFood = model.HousingWithoutFood,
                    TheFamilyIsOutside = model.TheFamilyIsOutside,
                    PeopleWithSpecialNeeds = model.PeopleWithSpecialNeeds,
                    RatingOfTheLastYear = model.RatingOfTheLastYear,
                    RatingPercentage = model.RatingPercentage,
                    HousingInPreviousYears = model.HousingInPreviousYears,
                    AcademicYear = model.AcademicYear,
                    UserId = user.Id,
                    PhaseId = ExistingPhase.Id,
                    Image = imagePath

                };

                _dbContext.Students.Add(Student);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync(); // تأكيد العملية إذا نجحت كل الخطوات

                return Ok(new { Message = "تم تسجيل الطالب بنجاح" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // التراجع عن جميع العمليات إذا فشلت أي خطوة
                return StatusCode(500, new { message = "An error occurred while registering the student.", error = ex.Message });
            }
        }

        [HttpPost("register/NewForeignStudent")]
        public async Task<IActionResult> RegisterNewForeignStudent([FromForm] NewForeignStudentRegistrationDto model)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var ExistingPhase = await _dbContext.Phases.FirstOrDefaultAsync(p => p.IsOpened == true);

                if (ExistingPhase == null)
                {
                    return BadRequest(new { message = "التقديم مغلق حالياً" });
                }


                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (model.Password != model.ConfirmPassword)
                    return BadRequest("كلمة السر غير متطابقة");

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "هذا الإيميل موجود مسبقاً في النظام" });
                }

                // Step 1: Create the ApplicationUser
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.Phone
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }

                bool exists = await _dbContext.Students
                             .AnyAsync(s => s.NationalIdOrPassportNumber == model.PassportNumber);

                if (exists)
                {
                    return BadRequest(new { message = "رقم جواز السفر موجود مسبقاَ" });
                }

                //  حفظ الصورة
                string? imagePath = null;
                if (model.Image != null && model.Image.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "students");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(stream);
                    }

                    imagePath = $"/images/students/{fileName}";
                }


                var Student = new NewForeignStudent()
                {
                    FullName = model.FullName,
                    StudentCode = model.StudentCode,
                    DateOfBirth = model.DateOfBirth,
                    BirthPlace = model.BirthPlace,
                    Gender = model.Gender,
                    PlaceOfResidence = model.PlaceOfResidence,
                    Address = model.Address,
                    Nationality = model.Nationality,
                    Country = model.Country,
                    PassportIssuingAuthority = model.PassportIssuingAuthority,
                    NationalIdOrPassportNumber = model.PassportNumber,
                    College = model.College,
                    HousingType = model.HousingType,
                    HousingWithoutFood = model.HousingWithoutFood,
                    HighSchoolDivision = model.HighSchoolDivision,
                    HighSchoolGPA = model.HighSchoolGPA,
                    HighSchoolPercentage = model.HighSchoolPercentage,
                    AcademicYear = null,
                    UserId = user.Id,
                    PhaseId = ExistingPhase.Id,
                    Image = imagePath
                };

                _dbContext.Students.Add(Student);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { Message = "تم تسجيل الطالب بنجاح" });

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "An error occurred while registering the student.", error = ex.Message });
            }
        }

        [HttpPost("register/OldForeignStudent")]
        public async Task<IActionResult> RegisterOldForeignStudent([FromForm] OldForeignStudentRegistrationDto model)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {

                var ExistingPhase = await _dbContext.Phases.FirstOrDefaultAsync(p => p.IsOpened == true);

                if (ExistingPhase == null)
                {
                    return BadRequest(new { message = "التقديم مغلق حالياً" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (model.Password != model.ConfirmPassword)
                    return BadRequest("كلمة السر غير متطابقة");

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "هذا الإيميل موجود مسبقاً في النظام" });
                }

                // Step 1: Create the ApplicationUser
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }

                bool exists = await _dbContext.Students
                             .AnyAsync(s => s.NationalIdOrPassportNumber == model.PassportNumber);

                if (exists)
                {
                    return BadRequest(new { message = "رقم جواز السفر موجود مسبقاَ" });
                }

                //  حفظ الصورة
                string? imagePath = null;
                if (model.Image != null && model.Image.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "students");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(stream);
                    }

                    imagePath = $"/images/students/{fileName}";
                }


                var Student = new OldForeignStudent()
                {
                    FullName = model.FullName,
                    StudentCode = model.StudentId,
                    DateOfBirth = model.BirthDate,
                    BirthPlace = model.PlaceOfBirth,
                    Gender = model.Gender,
                    PlaceOfResidence = model.CountryOfResidence,
                    Address = model.ResidentialAddress,
                    Nationality = model.Nationality,
                    HousingType = model.AccommodationType,
                    HousingWithoutFood = model.IsHousingWithoutFood,
                    Country = model.CountryOfResidence,
                    PassportIssuingAuthority = model.IssuingAuthority,
                    NationalIdOrPassportNumber = model.PassportNumber,
                    College = model.CollegeName,
                    RatingOfTheLastYear = model.LastYearRating,
                    RatingPercentage = model.LastYearRatingPercentage,
                    HousingInPreviousYears = model.PreviousHousingDetails,
                    AcademicYear = model.AcademicYear,
                    UserId = user.Id,
                    PhaseId = ExistingPhase.Id,
                    Image = imagePath
                };

                _dbContext.Students.Add(Student);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { Message = "تم تسجيل الطالب بنجاح" });

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // التراجع عن جميع العمليات إذا فشلت أي خطوة
                return StatusCode(500, new { message = "An error occurred while registering the student.", error = ex.Message });
            }
        }

        [HttpPost("Login")]
        public async Task<ActionResult<object>> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(new { Message = "البريد الإلكتروني أو كلمة المرور غير صالحة." });

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                return Unauthorized(new { Message = "البريد الإلكتروني أو كلمة المرور غير صالحة." });

            // Get roles
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(role))
                return Unauthorized(new { Message = "المستخدم لا يمتلك صلاحية . برجاء التواصل مع الإدارة." });

            // Generate token
            var token = await _authservice.CreateTokenAsync(user, _userManager);

            return Ok(new
            {
                message = "success",
                user = new
                {
                    name = user.UserName,
                    email = user.Email,
                    role = role
                },
                token = token
            });
        }

        [HttpPost("verify-token")]
        public async Task<IActionResult> VerifyToken()
        {
            // Get token from Authorization header
            string authorizationHeader = Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return Unauthorized(new { Message = "No valid Bearer token provided" });
            }

            // Extract the token by removing "Bearer " prefix
            var token = authorizationHeader.Substring("Bearer ".Length).Trim();
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JWT:TokenKey"]);

            try
            {
                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:ValidIssure"],
                    ValidAudience = _configuration["JWT:ValidAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };

                var principal = tokenHandler.ValidateToken(token, parameters, out SecurityToken validatedToken);

                if (validatedToken is JwtSecurityToken jwtToken &&
                    jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    var userEmail = principal.FindFirst(ClaimTypes.Email)?.Value;
                    var user = await _userManager.FindByEmailAsync(userEmail);
                    if (user == null)
                        return Unauthorized(new { Message = "User not found" });

                    return Ok(new
                    {
                        message = "Token is valid",
                        user = new
                        {
                            name = user.UserName,
                            email = user.Email,
                            roles = await _userManager.GetRolesAsync(user)
                        }
                    });
                }

                return Unauthorized(new { Message = "Invalid token" });
            }
            catch (SecurityTokenExpiredException)
            {
                return Unauthorized(new { Message = "Token has expired" });
            }
            catch (Exception)
            {
                return Unauthorized(new { Message = "Invalid token" });
            }
        }

        [HttpGet("GetPhasesDates")]
        public async Task<ActionResult<GetPhaseDto>> GetPhasesDates()
        {
            var phases = await _dbContext.Phases
                                         .Select(p => new GetPhaseDto
                                         {
                                             PhaseName = p.PhaseName,
                                             StartDate = p.StartDate,
                                             EndDate = p.EndDate
                                         })
                                         .ToListAsync();

            return Ok(phases);
        }

        [HttpGet("CheckStudentAcceptance")]
        public async Task<ActionResult<string>> CheckStudentAcceptance([FromQuery] string NationalIdOrPassportNumber)
        {
            if (string.IsNullOrWhiteSpace(NationalIdOrPassportNumber))
                return BadRequest("National ID or Passport Number is required.");

            var student = await _dbContext.Students
                .Where(s => s.NationalIdOrPassportNumber == NationalIdOrPassportNumber)
                .Select(s => new { s.Id, IsAccepted = _dbContext.AcceptedStudents.Any(a => a.StudentId == s.Id) })
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound("Student not found.");

            return Ok(student.IsAccepted ? "You are Accepted" : "Not Accepted Yet");
        }





    }
}
