using AuthAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthAPI.Controllers
{

    public class UserRegistrationModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }

    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public static class IdentityUserEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityUserEndpoints(this IEndpointRouteBuilder app) //static method
        {
            app.MapPost("/signup", CreateUser);

            app.MapPost("/api/signin", SignIn);

            return app;
        }
        private static async Task <IResult> CreateUser(UserManager<AppUser> UserManager,
            [FromBody] UserRegistrationModel UserRegistrationModel)
        {
            AppUser User = new AppUser()
            {
                UserName = UserRegistrationModel.Email,
                Email = UserRegistrationModel.Email,
                FullName = UserRegistrationModel.FullName,

            };
            var result = await UserManager.CreateAsync(
                User,
                UserRegistrationModel.Password);

            if (result.Succeeded)
                return Results.Ok(result);
            else
                return Results.BadRequest(result);
        }
        private static async Task<IResult> SignIn(UserManager<AppUser> UserManager,
                [FromBody] LoginModel loginModel,IOptions<AppSettings> appSettings)
        {
            var user = await UserManager.FindByEmailAsync(loginModel.Email);
            if (user != null && await UserManager.CheckPasswordAsync(user, loginModel.Password))
            {
                var signInKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    appSettings.Value.JWTSecret)
                    );
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                        {
                new Claim("UserID",user.Id.ToString())
                        }),
                    Expires = DateTime.UtcNow.AddDays(1),
                    SigningCredentials = new SigningCredentials(
                            signInKey,
                            SecurityAlgorithms.HmacSha256Signature
                            )
                };
                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var token = tokenHandler.WriteToken(securityToken);
                return Results.Ok(token);
            }
            else
                return Results.BadRequest(new { message = "UserName or password is incorrect" });

        }
    }
}
