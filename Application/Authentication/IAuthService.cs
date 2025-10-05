using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Authentication
{
    public interface IAuthService
    {
        Task<string> CreateTokenAsync(ApplicationUser user, UserManager<ApplicationUser> userManager);
    }
}
