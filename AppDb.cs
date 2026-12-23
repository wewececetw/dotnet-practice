using Microsoft.EntityFrameworkCore;

public class Order
{
    public int Id { get; set; }
    public int Amount { get; set; }

}

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}