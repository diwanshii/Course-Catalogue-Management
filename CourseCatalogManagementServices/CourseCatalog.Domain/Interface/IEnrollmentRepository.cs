namespace CourseCatalogManagementServices.CourseCatalog.Domain.Interface
{
    public interface IEnrollmentRepository
    {
        public Task<bool> EnrollAsync(int userId, int courseId);

        public Task<bool> DeleteEnrollmentAsync(int EnrollmentID);
    }
}
