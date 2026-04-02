using StudentManageApp.Models.Entities;

namespace StudentManageApp.Services.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task AddStudentAsync(Student student);
    }
}
