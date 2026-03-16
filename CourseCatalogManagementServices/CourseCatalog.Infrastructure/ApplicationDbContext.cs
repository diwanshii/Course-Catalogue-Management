using CourseCatalogManagementServices.CourseCatalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalogManagementServices.CourseCatalog.Infrastructure
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enrollment>()
       .HasOne(e => e.user)
       .WithMany(u => u.Enrollments)
       .HasForeignKey(e => e.UserID);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseID);

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    EnrollmentID=1,
                    UserID=5,
                    CourseID=2,
                    
                },new Enrollment {
                    EnrollmentID= 2,
                    UserID= 6,
                    CourseID= 2,
                    
                },new Enrollment
                {
                EnrollmentID= 3,
                UserID= 5,
                CourseID=1,
                
                });


            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    CourseID = 1,
                    CourseTitle = "C# Fundamentals",
                    CourseDescription = "Introduction to C# programming and .NET basics",
                    CourseCategory = "Programming",
                    Instructor = "John Smith",
                    StartDate = new DateOnly(2025, 4, 1),
                    EndDate = new DateTime(2025, 4, 30),
                    Capacity = 20,
                    CourseTag = "Beginner"
                },

    new Course
    {
        CourseID = 2,
        CourseTitle = "ASP.NET Core MVC",
        CourseDescription = "Build web apps using ASP.NET Core MVC framework",
        CourseCategory = "Web Development",
        Instructor = "Emily Johnson",
        StartDate = new DateOnly(2025, 5, 10),
        EndDate = new DateTime(2025, 6, 10),
        Capacity = 25,
        CourseTag = "Intermediate"
    },

    new Course
    {
        CourseID = 3,
        CourseTitle = "Entity Framework Core",
        CourseDescription = "Learn ORM concepts using EF Core",
        CourseCategory = "Database",
        Instructor = "Michael Brown",
        StartDate = new DateOnly(2025, 6, 5),
        EndDate = new DateTime(2025, 7, 5),
        Capacity = 15,
        CourseTag = "Backend"
    },

    new Course
    {
        CourseID = 4,
        CourseTitle = "JavaScript Basics",
        CourseDescription = "Learn fundamentals of JavaScript programming",
        CourseCategory = "Frontend",
        Instructor = "Sarah Davis",
        StartDate = new DateOnly(2025, 7, 1),
        EndDate = new DateTime(2025, 7, 20),
        Capacity = 30,
        CourseTag = "Beginner"
    },

    new Course
    {
        CourseID = 5,
        CourseTitle = "SQL for Developers",
        CourseDescription = "Database querying and optimization using SQL",
        CourseCategory = "Database",
        Instructor = "David Wilson",
        StartDate = new DateOnly(2025, 8, 15),
        EndDate = new DateTime(2025, 9, 15),
        Capacity = 18,
        CourseTag = "SQL"

    }
    );
     }   
    }
}
