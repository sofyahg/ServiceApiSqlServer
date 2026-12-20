using Microsoft.EntityFrameworkCore;
using ServiceApi;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();
using (var scope = app.Services.CreateScope()) { scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate(); }
app.UseDefaultFiles(); app.UseStaticFiles();
app.MapGet("/api/clients", async (AppDbContext db) => await db.Clients.AsNoTracking().ToListAsync());
app.MapGet("/api/services", async (AppDbContext db) => await db.Services.AsNoTracking().ToListAsync());
app.MapGet("/api/masters", async (AppDbContext db) => await db.Masters.AsNoTracking().ToListAsync());
app.MapGet("/api/appointments", async (AppDbContext db) => await db.Appointments.AsNoTracking().Select(a => new { a.Id, Client = a.Client.Name, Service = a.Service.Name, Master = a.Master.Name, a.StartAt, a.Status }).ToListAsync());
app.Run();
