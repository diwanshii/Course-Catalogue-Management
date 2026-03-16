using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CourseCatalogManagementServices.CourseCatalog.Domain
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }
        public string PasswordHashed { get; set; }
        [Required]
        public string Role { get; set; }
        
        public int AvailableLimit { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }

    }
}
