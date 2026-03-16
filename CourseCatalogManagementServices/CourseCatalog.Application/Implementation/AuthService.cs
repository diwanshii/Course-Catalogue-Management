using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.DTO;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IAuthRepository authRepository, IConfiguration configuration)
    {
        _authRepository = authRepository;
        _configuration = configuration;
    }

    public async Task<bool> RegisterAsync(RegisterDTO registerDTO)
    {
        User user = new User
        {
            UserName = registerDTO.UserName,
            Role = registerDTO.Role,
            AvailableLimit = (registerDTO.Role == "Student"?5:0)
        };

        var passwordHasher = new PasswordHasher<User>();

        user.PasswordHashed = passwordHasher.HashPassword(user, registerDTO.Password);

        await _authRepository.CreateUserAsync(user);

        return true;
    }

    public async Task<string?> LoginAsync(LoginDTO loginDTO)
    {
        User? user = await _authRepository.GetUserAsync(loginDTO.UserName);

        if (user == null)
            return null;

        var passwordHasher = new PasswordHasher<User>();

        var result = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHashed,
            loginDTO.Password
        );

        if (result == PasswordVerificationResult.Failed)
            return null;

        return GenerateToken(user);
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
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(60),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
