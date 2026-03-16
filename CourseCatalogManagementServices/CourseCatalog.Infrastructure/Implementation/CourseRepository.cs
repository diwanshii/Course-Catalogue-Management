using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;
using CourseCatalogManagementServices.CourseCatalog.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalogManagementServices.CourseCatalog.Infrastructure.Implementation
{
    public class CourseRepository:ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context) { 
            _context= context;
        }

        public async Task<Course> GetByIDAsync(int id) {
            return await _context.Courses.FindAsync(id);
        }

        public async Task<IEnumerable<Course>> GetCoursesAsync(int PageNo)
        {
            int PageSize = 10;
            var Courses = await _context.Courses.ToListAsync();
            return  Courses.Skip((PageNo-1)*PageSize).Take(PageSize);
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> UpdateCourseAsync(int id)
        {
            Course FoundCourse=await GetByIDAsync(id);
            if (FoundCourse == null) { 
                return false;
            }
            _context.Courses.Update(FoundCourse);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCourseAsync(int id) { 
            Course FoundCourse= await GetByIDAsync(id);
            if (FoundCourse == null)
            {
                return false;
            }
            _context.Courses.Remove(FoundCourse);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> EnrollCourseAsync(int id)
        {
            Course FoundCourse = await GetByIDAsync(id);
            if (FoundCourse == null)
            {
                return false;
            }
            if (FoundCourse.Capacity > 0)
            {
                FoundCourse.Capacity--;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
