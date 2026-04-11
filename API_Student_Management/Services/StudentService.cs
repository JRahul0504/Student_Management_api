using API_Student_Management.Models;
using API_Student_Management.Repositories;

namespace API_Student_Management.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Student>> GetAll()
            => await _repo.GetAll();

        public async Task<Student> GetById(int id)
        {
            var student = await _repo.GetById(id);

            if (student == null)
                throw new Exception("Student not found");

            return student;
        }

        public async Task Add(Student student)
        {
            if (string.IsNullOrEmpty(student.Name))
                throw new Exception("Name is required");

            await _repo.Add(student);
        }

        public async Task Update(Student student)
        {
            await _repo.Update(student);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }
    }
}