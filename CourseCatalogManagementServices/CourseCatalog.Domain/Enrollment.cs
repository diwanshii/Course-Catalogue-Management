using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CourseCatalogManagementServices.CourseCatalog.Domain
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentID { get; set; }
        public int CourseID { get; set; }
        public Course Course { get; set; }
        public int UserID { get; set; }
        public User user { get; set; }
        

        
    }
}
