namespace CourseCatalogManagementServices.CourseCatalog.Domain.Interface
{
    public interface IAuthRepository
    {
        public  Task<User?> GetUserAsync(string UserName);
        public Task<User> CreateUserAsync(User user);
    }
}
