using System.ComponentModel.DataAnnotations;

namespace CourseCatalogManagementServices.CourseCatalog.Domain
{
    public class Course
    {
        [Key]
        public int CourseID { get; set; }
        [Required]
        [MaxLength(25)]
        public string CourseTitle { get; set; }
        [MaxLength(100)]
        public string CourseDescription { get; set; }
        public string CourseCategory { get; set; }
        [Required]
        public string Instructor {  get; set; }

        public DateOnly StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [Required]
        [Range(1,30)]
        public int Capacity { get; set; }
        public string CourseTag { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
