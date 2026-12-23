using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;


[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IPaymentService _payment;
    public OrdersController(IPaymentService payment)
    {
        _payment = payment;
    }

    [HttpGet("{id}/status")]
    public IActionResult Show(int id)
    {
        return Ok(new { id, status = "paid" });
    }

    [HttpPost]
    public IActionResult Store(CreateOrderRequest request)
    {
        return Ok(new { message = _payment.Pay(request.Amount) });
    }

    public class CreateOrderRequest
    {
        [Range(1, 100000)]
        public int Amount { get; set; }
    }
}
public interface IPaymentService { string Pay(int amount); }

public class FakePaymentService : IPaymentService
{
    private readonly List<int> _cart = new();
    public string Pay(int amount) { _cart.Add(amount); return $"save: {string.Join(",", _cart)}"; }
}
