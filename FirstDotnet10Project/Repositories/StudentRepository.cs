
using FirstDotnet10Project.Dto;
using FirstDotnet10Project.Models;

namespace FirstDotnet10Project.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Students> GetAllStudents()
        {
            return _context.Students.ToList();
        }

        public String AddStudent(StudentDto student)
        {
            _context.Students.Add(new Students
            {
                StudentName = student.StudentName,
                Class = student.Class,
                Age = student.Age,
                City = student.City,
                Email = student.Email,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DOB = student.DOB
            });

            _context.SaveChanges();
            return "Student Added successfully";
        }

        public string UpdateStudent(StudentDtoUpdate student)
        {
            var data = _context.Students.FirstOrDefault(x => x.Id == student.Id);
            if (data == null)
            {
                return "Student not found";
            }

            data.Age = student.Age;
            data.StudentName = student.StudentName;
            data.Class = student.Class;
            data.City = student.City;
            data.Email = student.Email;
            data.FatherName = student.FatherName;
            data.MotherName = student.MotherName;
            data.DOB = student.DOB;

            _context.Students.Update(data);
            _context.SaveChanges();

            return "Student Updated Successfully";
        }

        public string DeleteStudent(int student)
        {
            var data = _context.Students.FirstOrDefault(x => x.Id == student);
            if (data == null)
            {
                return "Student not found";
            }

            _context.Students.Remove(data);
            _context.SaveChanges();

            return "Student Deleted Successfully";
        }
    }
}



