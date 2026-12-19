using Kindergarten.DataAccess.DAO;
using Kindergarten.DataAccess.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Kindergarten.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ServiceRepository _repo;

    public ServicesController(ServiceRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public ActionResult<List<PaidService>> GetAllServices()
    {
        return Ok(_repo.GetAllServices());
    }

    [HttpGet("{serviceId}/children")]
    public ActionResult<List<Child>> GetChildrenByService(int serviceId)
    {
        return Ok(_repo.GetChildrenByService(serviceId));
    }

    [HttpGet("total-cost")]
    public ActionResult<decimal> GetTotalProvidedServicesCost()
    {
        return Ok(new { totalProvidedServicesCost = _repo.CalculateTotalProvidedServicesCost() });
    }

    [HttpGet("total-debt")]
    public ActionResult<decimal> GetTotalDebt()
    {
        return Ok(new { totalDebt = _repo.CalculateTotalDebt() });
    }

    [HttpGet("{serviceId}/total-cost")]
    public ActionResult<decimal> GetTotalCostByService(int serviceId)
    {
        return Ok(new { serviceId, totalCost = _repo.CalculateTotalCostByService(serviceId) });
    }

    [HttpPost("enroll")]
    public async Task<IActionResult> EnrollChild(int childId, int serviceId, int monthsCount)
    {
        var enrollment = await _repo.EnrollChild(childId, serviceId, monthsCount);
        return Ok(enrollment);
    }
}
