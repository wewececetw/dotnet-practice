using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IPaymentService, FakePaymentService>();
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=app.db"));

var app = builder.Build();
using (var s = app.Services.CreateScope()) s.ServiceProvider.GetRequiredService<AppDb>().Database.EnsureCreated();
app.MapControllers();
app.Run();
