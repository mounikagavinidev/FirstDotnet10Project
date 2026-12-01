using FirstDotnet10Project.Dto;
using FirstDotnet10Project.Models;

namespace FirstDotnet10Project.Repositories
{
    public interface IStudentRepository
    {
        List<Students> GetAllStudents();
        string AddStudent(StudentDto student);
        string UpdateStudent(StudentDtoUpdate student);
        string DeleteStudent(int student);
    }
}
