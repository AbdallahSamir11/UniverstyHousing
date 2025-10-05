using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Authentication
{
    public class TokenService : IAuthService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Payload [ Registered claims , Private claims ]

        // Praivate claims
        public async Task<string> CreateTokenAsync(ApplicationUser user, UserManager<ApplicationUser> userManager)
        {
            var AuthClaims = new List<Claim>()
        {
                new Claim (ClaimTypes.Name,user.UserName),
                new Claim (ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
        };

            var UserRoles = await userManager.GetRolesAsync(user);

            AuthClaims.AddRange(UserRoles.Select(role => new Claim(ClaimTypes.Role, role)));

            var AuthKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:TokenKey"] ?? string.Empty));

            var Token = new JwtSecurityToken(

                //Registered claims
                issuer: _configuration["JWT:ValidIssure"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddMinutes(double.Parse(_configuration["JWT:DurationInMinutes"] ?? "0")),
                //////////////////////////////////////////////////
                claims: AuthClaims,  // Praivate claims
                signingCredentials: new SigningCredentials(AuthKey, SecurityAlgorithms.HmacSha256) // SecurityAlgorithm

                );

            return new JwtSecurityTokenHandler().WriteToken(Token);


        }
    }
}
