using System.Collections.Generic;
using System.Linq;
using Assignment2.Interfaces;
using Assignment2.Models;

namespace Assignment2.Services;

public class StudentService : IStudentService
{
    private static readonly List<Student> _students =
    [
        new Student { Id = 1, Name = "Ali", Age = 20 },
        new Student { Id = 2, Name = "Mona", Age = 22 }
    ];

    public List<Student> GetAll() => _students;

    public Student? GetById(int id) => _students.FirstOrDefault(s => s.Id == id);

    public Student Add(Student student)
    {
        var newId = _students.Count == 0 ? 1 : _students.Max(s => s.Id) + 1;
        student.Id = newId;
        _students.Add(student);
        return student;
    }
}
