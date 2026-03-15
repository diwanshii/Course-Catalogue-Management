using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using CourseCatalogManagementServices.CourseCatalog.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalogManagementServices.CourseCatalog.Application.Implementation
{
    public class LoginRepository:ILoginRepository
    {
        private readonly ApplicationDbContext _context;

        public LoginRepository(ApplicationDbContext context)
        {
            _context = context; 
        }
        public async Task<User?> GetUserAsync(string UserName)
        {
            return await _context.Users
            .FirstOrDefaultAsync(x => x.UserName == UserName);
        }

        public async Task<User> CreateUserAsync(User user) {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
