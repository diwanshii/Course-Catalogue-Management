using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.DTO;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterDTO registerDTO);

    Task<string?> LoginAsync(LoginDTO loginDTO);
}