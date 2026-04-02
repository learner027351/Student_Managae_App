using StudentManageApp.Models.Entities;
using StudentManageApp.Services.Interfaces;

using StudentManageApp.Repositories.Interfaces;
using StudentManageApp.Events;

namespace StudentManageApp.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public event StudentEnrolledHandler OnStudentEnrolled;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task AddStudentAsync(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));
            await _repo.AddAsync(student);

            OnStudentEnrolled?.Invoke(this, $"Student {student.Name} enrolled");
        }
    }
}
