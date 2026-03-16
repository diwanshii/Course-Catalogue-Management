using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CourseCatalogManagementServices.CourseCatalog.Infrastructure.Implementation
{
    public class EnrollmentRepository:IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteEnrollmentAsync(int EnrollmentID)
        {
            var enrollment = await _context.Enrollments.FindAsync(EnrollmentID);
            if (enrollment == null)
            {
                return false;
            }
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;

            
        }

        public async Task<bool> EnrollAsync(int userId, int courseId)
        {
            var course=await _context.Courses.FindAsync(courseId);
            var user = await _context.Users.FindAsync(userId);

            if (course == null||user==null)
            {
                return false;
            }

            if (course.Capacity <= 0)
            {
                return false;
            }
            
            if (user.AvailableLimit <= 0)
            {
                return false;
            }
            user.AvailableLimit--;
            var AlreadyEnrolled = await _context.Enrollments.AnyAsync(e => e.UserID == userId && e.CourseID == courseId);


            if (AlreadyEnrolled) {
                return false;
            }
            var newData = new Enrollment
            {
                CourseID = courseId,
                UserID = userId,
            };
            await _context.Enrollments.AddAsync(newData);
            
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
