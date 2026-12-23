using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController, Route("api/db-orders")]
public class DbOrdersController(AppDb db) : ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        var orders = db.Orders.Include(o => o.Customer).ToList();
        return Ok(orders);
    }
   
    [HttpPost("{amount}/{name}")]
    public IActionResult Store(int amount, string name)
    {
        var customer = new Customer { Name = name };
        var order = new Order {Amount = amount, Customer = customer};
        db.Orders.Add(order);
        db.SaveChanges();
        return Ok(order);
    }

    [HttpPut("{id}/{amount}")]
    public IActionResult Update(int id, int amount)
    {
        var order = db.Orders.First(o => o.Id == id);
        order.Amount = amount;
        db.SaveChanges();
        return Ok(order);
    }
}