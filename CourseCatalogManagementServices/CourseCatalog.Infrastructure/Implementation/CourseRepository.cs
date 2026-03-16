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
            
            return await _context.Courses.Skip((PageNo-1)*PageSize).Take(PageSize).ToListAsync();
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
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
        

    }
}
