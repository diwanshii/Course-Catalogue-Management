namespace CourseCatalogManagementServices.CourseCatalog.Domain.Interface
{
    public interface ICourseRepository
    {
        public  Task<Course> GetByIDAsync(int id);
        public Task<IEnumerable<Course>> GetCoursesAsync(int PageNo);
        public Task<Course> CreateCourseAsync(Course course);
        public Task<bool> UpdateCourseAsync(int id);
        public Task<bool> DeleteCourseAsync(int id);

        public Task<bool> EnrollCourseAsync(int id);
    }
}
