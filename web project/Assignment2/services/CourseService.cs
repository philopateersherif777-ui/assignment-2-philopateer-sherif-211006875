using System.Collections.Generic;
using System.Linq;
using Assignment2.Interfaces;
using Assignment2.Models;

namespace Assignment2.Services;

public class CourseService : ICourseService
{
    private static readonly List<Course> _courses =
    [
        new Course { Id = 1, Title = "Web Engineering", Credits = 3 },
        new Course { Id = 2, Title = "Databases", Credits = 4 }
    ];

    public List<Course> GetAll() => _courses;

    public Course? GetById(int id) => _courses.FirstOrDefault(c => c.Id == id);

    public Course Add(Course course)
    {
        var newId = _courses.Count == 0 ? 1 : _courses.Max(c => c.Id) + 1;
        course.Id = newId;
        _courses.Add(course);
        return course;
    }
}
