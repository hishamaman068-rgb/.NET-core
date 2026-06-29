
using WebApplication1.Models.StudentApi.Models;

namespace StudentApi.Services
{
    public class StudentService
    {
        private static List<Student> students = new List<Student>()
        {
            new Student
            {
                Id = 1,
                Name = "Hisham",
                Age = 22,
                Course = "DotNet"
            },
            new Student
            {
                Id = 2,
                Name = "Rahul",
                Age = 23,
                Course = "Angular"
            }
        };

        public List<Student> GetAll()
        {
            return students;
        }

        public Student GetById(int id)
        {
            return students.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Student student)
        {
            students.Add(student);
        }

        public void Update(int id, Student student)
        {
            var data = students.FirstOrDefault(x => x.Id == id);

            if (data != null)
            {
                data.Name = student.Name;
                data.Age = student.Age;
                data.Course = student.Course;
            }
        }

        public void Delete(int id)
        {
            var data = students.FirstOrDefault(x => x.Id == id);

            if (data != null)
            {
                students.Remove(data);
            }
        }
    }
}