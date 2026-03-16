using CourseCatalogManagementServices.CourseCatalog.Domain;

namespace CourseCatalogManagementServices.CourseCatalog.Application.Interface
{

    public interface ICourseService
    {
        Task<Course> GetByIdAsync(int id);

        Task<IEnumerable<Course>> GetCoursesAsync(int PageNo);

        Task<Course> CreateCourseAsync(Course course);

        Task<bool> UpdateCourseAsync(int id);

        Task<bool> DeleteCourseAsync(int id);

        Task<bool> EnrollCourseAsync(int id);
    }
}


