using Kindergarten.DataAccess.DAO;
using Kindergarten.DataAccess.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Kindergarten.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChildrenController : ControllerBase
{
    private readonly ChildRepository _repo;

    public ChildrenController(ChildRepository repo)
    {
        _repo = repo;
    }

    [HttpGet("{childId}/card")]
    public ActionResult<Child> GetChildCard(int childId)
    {
        var card = _repo.GetChildCard(childId);
        if (card is null) return NotFound();
        return Ok(card);
    }

    [HttpGet("{childId}/payments")]
    public ActionResult<List<Payment>> GetCompletedPayments(int childId)
    {
        return Ok(_repo.GetCompletedPaymentsByChild(childId));
    }

    [HttpGet("{childId}/debts")]
    public ActionResult<List<ChildDebtDto>> GetDebts(int childId)
    {
        return Ok(_repo.GetDebtsByChild(childId));
    }

    [HttpPost("{childId}/pay")]
    public async Task<IActionResult> MakePayment(int childId, int serviceId, decimal amount)
    {
        var payment = await _repo.AddPayment(childId, serviceId, amount);
        return Ok(payment);
    }
}
