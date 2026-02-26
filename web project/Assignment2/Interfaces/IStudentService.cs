using Assignment2.Models;

namespace Assignment2.Interfaces;

public interface IStudentService
{
    List<Student> GetAll();
    Student? GetById(int id);
    Student Add(Student student);
}
