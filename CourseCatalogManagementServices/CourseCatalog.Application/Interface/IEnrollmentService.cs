namespace CourseCatalogManagementServices.CourseCatalog.Application.Interface
{
    public interface IEnrollmentService
    {
        public Task<bool> EnrollAsync(int userId, int courseId);

        public Task<bool> DeleteEnrollmentAsync(int EnrollmentID);
    }
}
