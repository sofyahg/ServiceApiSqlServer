using Microsoft.EntityFrameworkCore;
namespace ServiceApi.Infrastructure;
public interface IRepository<T> where T:class,IEntity {
 Task<List<T>> GetAllAsync(); Task<T?> GetByIdAsync(int id); Task AddAsync(T entity); void Update(T entity); void Remove(T entity); Task SaveAsync();
}
public class EfRepository<T>(AppDbContext db):IRepository<T> where T:class,IEntity {
 public Task<List<T>> GetAllAsync()=>db.Set<T>().AsNoTracking().OrderBy(x=>x.Id).ToListAsync();
 public Task<T?> GetByIdAsync(int id)=>db.Set<T>().FirstOrDefaultAsync(x=>x.Id==id);
 public async Task AddAsync(T entity)=>await db.Set<T>().AddAsync(entity);
 public void Update(T entity)=>db.Entry(entity).State=EntityState.Modified;
 public void Remove(T entity)=>db.Set<T>().Remove(entity);
 public Task SaveAsync()=>db.SaveChangesAsync();
}
public sealed class ApiException(int statusCode,string message):Exception(message) { public int StatusCode { get; }=statusCode; }
