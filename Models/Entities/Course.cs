namespace StudentManageApp.Models.Entities
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
