using CourseCatalogManagementServices.CourseCatalog.Application.Interface;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;

namespace CourseCatalogManagementServices.CourseCatalog.Application.Implementation
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }
        public async Task<bool> DeleteEnrollmentAsync(int EnrollmentID)
        {
            return await _enrollmentRepository.DeleteEnrollmentAsync(EnrollmentID);
        }

        public async Task<bool> EnrollAsync(int userId, int courseId)
        {
            return await _enrollmentRepository.EnrollAsync(userId, courseId);
        }
    }
}
