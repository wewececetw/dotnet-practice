using Microsoft.AspNetCore.Mvc;
[ApiController, Route("api/db-orders")]
public class DbOrdersController(AppDb db) : ControllerBase
{
    [HttpPost("{amount}")]
    public IActionResult Store(int amount)
    {
        db.Orders.Add(new Order { Amount = amount });
        db.SaveChanges();
        return Ok(db.Orders.ToList());
    }
}