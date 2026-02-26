using Assignment2.Interfaces;
using Assignment2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    // 1) GET api/students
    [HttpGet]
    public ActionResult<List<Student>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    // 2) GET api/students/1
    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = _service.GetById(id);
        return student is null ? NotFound("Student not found") : Ok(student);
    }

    // 3) POST api/students
    [HttpPost]
    public ActionResult<Student> Add(Student student)
    {
        var created = _service.Add(student);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
