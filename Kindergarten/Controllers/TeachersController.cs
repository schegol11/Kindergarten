using Kindergarten.DataAccess.DAO;
using Kindergarten.DataAccess.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Kindergarten.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController : ControllerBase
{
    private readonly TeacherRepository _repo;

    public TeachersController(TeacherRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public ActionResult<List<Teacher>> GetAllTeachers()
    {
        return Ok(_repo.GetAllTeachers());
    }

    [HttpGet("{teacherId}/card")]
    public ActionResult<Teacher> GetTeacherCard(int teacherId)
    {
        var card = _repo.GetTeacherCard(teacherId);
        if (card is null) return NotFound();
        return Ok(card);
    }
}
