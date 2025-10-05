using Domain.Entities.Students;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Navigation property to Student
        public Student Student { get; set; } = null!;
    }
}
