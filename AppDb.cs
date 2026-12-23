using Microsoft.EntityFrameworkCore;


public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
public class Order
{
    public int Id { get; set; }
    public int Amount { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

}


public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();
}