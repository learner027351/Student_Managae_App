using System.ComponentModel.DataAnnotations;

namespace StudentManageApp.Models.Entities
{
    public class Student
    {
        
        public int StudentId { get; set; }

        [Required(ErrorMessage ="Name is Required")]
        public string? Name { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string? Email { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
