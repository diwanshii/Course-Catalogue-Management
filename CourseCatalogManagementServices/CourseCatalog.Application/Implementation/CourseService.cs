using CourseCatalogManagementServices.CourseCatalog.Application.Interface;
using CourseCatalogManagementServices.CourseCatalog.Domain;
using CourseCatalogManagementServices.CourseCatalog.Domain.Interface;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Course> GetByIdAsync(int id)
    {
        return await _courseRepository.GetByIDAsync(id);
    }

    public async Task<IEnumerable<Course>> GetCoursesAsync(int PageNo)
    {
        return await _courseRepository.GetCoursesAsync(PageNo);
    }

    public async Task<Course> CreateCourseAsync(Course course)
    {
        return await _courseRepository.CreateCourseAsync(course);
    }

    public async Task<bool> UpdateCourseAsync(int id)
    {
        return await _courseRepository.UpdateCourseAsync(id);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        return await _courseRepository.DeleteCourseAsync(id);
    }

    public async Task<bool> EnrollCourseAsync(int id)
    {
        return await _courseRepository.EnrollCourseAsync(id);
    }
}
