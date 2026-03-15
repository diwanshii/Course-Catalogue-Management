using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.DTO;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CourseCatalogManagementServices.CourseCatalog.API.Controllers
{
    [Route("/auth")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IConfiguration _configuration;

        public AuthController(ILoginRepository loginRepository, IConfiguration configuration)
        {
            _loginRepository = loginRepository;
            _configuration = configuration;
        }
        [HttpPost("/register")]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            User user = new User
            {
                UserName = registerDTO.UserName,
               
                Role = registerDTO.Role
            };
            user.PasswordHashed = new PasswordHasher<User>().
                                   HashPassword(user, registerDTO.Password);

            await _loginRepository.CreateUserAsync(user);
            return Ok("User Created");
        }
        [HttpPost("/login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO) { 
            User? user =await _loginRepository.GetUserAsync(loginDTO.UserName);
            if (user == null)
            {
                return Unauthorized("No such user found");
            }

            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHashed,loginDTO.Password) == PasswordVerificationResult.Failed) {
                return Unauthorized("Wrong Password");
            }
            

            var token =GenerateToken(user);
            return Ok(new { token });
        }


        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
                );

            var creds = new SigningCredentials(
        key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
