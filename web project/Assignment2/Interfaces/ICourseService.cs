using Assignment2.Models;

namespace Assignment2.Interfaces;

public interface ICourseService
{
    List<Course> GetAll();
    Course? GetById(int id);
    Course Add(Course course);
}
