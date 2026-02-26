using Assignment2.Interfaces;
using Assignment2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _service;

    public CoursesController(ICourseService service)
    {
        _service = service;
    }

    // 1) GET api/courses
    [HttpGet]
    public ActionResult<List<Course>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    // 2) GET api/courses/1
    [HttpGet("{id:int}")]
    public ActionResult<Course> GetById(int id)
    {
        var course = _service.GetById(id);
        return course is null ? NotFound("Course not found") : Ok(course);
    }

    // 3) POST api/courses
    [HttpPost]
    public ActionResult<Course> Add(Course course)
    {
        var created = _service.Add(course);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
