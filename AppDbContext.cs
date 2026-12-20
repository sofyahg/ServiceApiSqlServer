using Microsoft.EntityFrameworkCore;
namespace ServiceApi;
public interface IEntity { int Id { get; set; } }
public class Client : IEntity { public int Id {get;set;} public string Name {get;set;} = ""; public string Phone {get;set;} = ""; }
public class Service : IEntity { public int Id {get;set;} public string Name {get;set;} = ""; public decimal Price {get;set;} public int DurationMinutes {get;set;} }
public class Master : IEntity { public int Id {get;set;} public string Name {get;set;} = ""; public string Specialization {get;set;} = ""; }
public class Appointment : IEntity { public int Id {get;set;} public int ClientId {get;set;} public Client Client {get;set;} = null!; public int ServiceId {get;set;} public Service Service {get;set;} = null!; public int MasterId {get;set;} public Master Master {get;set;} = null!; public DateTime StartAt {get;set;} public string Status {get;set;} = ""; }
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {
 public DbSet<Client> Clients => Set<Client>(); public DbSet<Service> Services => Set<Service>(); public DbSet<Master> Masters => Set<Master>(); public DbSet<Appointment> Appointments => Set<Appointment>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.HasDefaultSchema("pz17");
  b.Entity<Client>().Property(x=>x.Name).IsRequired().HasMaxLength(100); b.Entity<Client>().Property(x=>x.Phone).IsRequired().HasMaxLength(20);
  b.Entity<Service>().Property(x=>x.Price).HasPrecision(10,2); b.Entity<Service>().Property(x=>x.Name).IsRequired().HasMaxLength(100); b.Entity<Master>().Property(x=>x.Name).IsRequired().HasMaxLength(100);
  b.Entity<Appointment>().HasOne(x=>x.Client).WithMany().HasForeignKey(x=>x.ClientId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasOne(x=>x.Service).WithMany().HasForeignKey(x=>x.ServiceId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Appointment>().HasOne(x=>x.Master).WithMany().HasForeignKey(x=>x.MasterId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Client>().HasData(new Client{Id=1,Name="Анна Иванова",Phone="+7 900 111-11-11"},new Client{Id=2,Name="Мария Петрова",Phone="+7 900 222-22-22"},new Client{Id=3,Name="Ольга Соколова",Phone="+7 900 333-33-33"},new Client{Id=4,Name="Иван Смирнов",Phone="+7 900 444-44-44"},new Client{Id=5,Name="Елена Кузнецова",Phone="+7 900 555-55-55"});
  b.Entity<Service>().HasData(new Service{Id=1,Name="Стрижка",Price=1200,DurationMinutes=60},new Service{Id=2,Name="Маникюр",Price=1500,DurationMinutes=90},new Service{Id=3,Name="Укладка",Price=900,DurationMinutes=45},new Service{Id=4,Name="Окрашивание",Price=3500,DurationMinutes=120},new Service{Id=5,Name="Уход за волосами",Price=1800,DurationMinutes=60});
  b.Entity<Master>().HasData(new Master{Id=1,Name="Алексей Орлов",Specialization="Стрижки"},new Master{Id=2,Name="Екатерина Волкова",Specialization="Маникюр"},new Master{Id=3,Name="Дарья Белова",Specialization="Укладки"},new Master{Id=4,Name="Наталья Морозова",Specialization="Окрашивание"},new Master{Id=5,Name="Ирина Фёдорова",Specialization="Уход"});
  b.Entity<Appointment>().HasData(Enumerable.Range(1,5).Select(i=>new Appointment{Id=i,ClientId=i,ServiceId=i,MasterId=i,StartAt=new DateTime(2026,12,21+i,10,0,0),Status="Запланирована"}).ToArray());
 }
}

