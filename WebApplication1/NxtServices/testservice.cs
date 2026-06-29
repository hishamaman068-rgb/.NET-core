using Microsoft.JSInterop.Infrastructure;
using WebApplication1.Models.StudentApi.Models;

namespace WebApplication1.NxtServices
{
    public class testservice
    {
        private List<Student> students = new List<Student>()
        {
            new Student
            {
                Id=1,
                Name="hisham",
                Age=22,
                Course="dotnet"
            },

            new Student
            {
                Id =2,
                Name="siyad",
                Course="dotnet",
                Age=25
            }
        };

        public List<Student> getall()
        {
            return students;
        }

        public Student getbyid(int id)
        {
            return students.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Student student)
        {
            students.Add(student);
        }

    }
}