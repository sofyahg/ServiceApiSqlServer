using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using ServiceApi.Dtos;
using ServiceApi.Infrastructure;
namespace ServiceApi.Services;
public interface ICrudService<TDto,TInput> {
 Task<List<TDto>> GetAllAsync(); Task<TDto> GetAsync(int id); Task<TDto> CreateAsync(TInput input); Task UpdateAsync(int id,TInput input); Task DeleteAsync(int id);
}
public abstract class CrudService<TEntity,TDto,TInput>(IRepository<TEntity> repository):ICrudService<TDto,TInput> where TEntity:class,IEntity {
 protected abstract TDto ToDto(TEntity entity); protected abstract TEntity ToEntity(TInput input);
 protected virtual Task ValidateReferencesAsync(TInput input)=>Task.CompletedTask;
 private static void Validate(TInput input) { var results=new List<ValidationResult>(); if(input is null || !Validator.TryValidateObject(input,new ValidationContext(input),results,true)) throw new ApiException(400,string.Join("; ",results.Select(r=>r.ErrorMessage))); }
 public async Task<List<TDto>> GetAllAsync()=>(await repository.GetAllAsync()).Select(ToDto).ToList();
 public async Task<TDto> GetAsync(int id)=>ToDto(await Find(id));
 public async Task<TDto> CreateAsync(TInput input){Validate(input);await ValidateReferencesAsync(input);var entity=ToEntity(input);await repository.AddAsync(entity);await repository.SaveAsync();return ToDto(entity);}
 public async Task UpdateAsync(int id,TInput input){Validate(input);await ValidateReferencesAsync(input);var existing=await Find(id);var values=ToEntity(input); Copy(values,existing); repository.Update(existing); await repository.SaveAsync();}
 public async Task DeleteAsync(int id){var entity=await Find(id); repository.Remove(entity);try{await repository.SaveAsync();}catch(DbUpdateException){throw new ApiException(409,"Запись используется другими данными и не может быть удалена.");}}
 protected abstract void Copy(TEntity source,TEntity target);
 private async Task<TEntity> Find(int id)=>await repository.GetByIdAsync(id)??throw new ApiException(404,$"Объект с ID {id} не найден.");
}
public class ClientService(IRepository<Client> r):CrudService<Client,ClientDto,ClientInput>(r) { protected override ClientDto ToDto(Client x)=>x.ToDto(); protected override Client ToEntity(ClientInput x)=>x.ToEntity(); protected override void Copy(Client s,Client t){t.Name=s.Name;t.Phone=s.Phone;} }
public class ServiceService(IRepository<Service> r):CrudService<Service,ServiceDto,ServiceInput>(r) { protected override ServiceDto ToDto(Service x)=>x.ToDto(); protected override Service ToEntity(ServiceInput x)=>x.ToEntity(); protected override void Copy(Service s,Service t){t.Name=s.Name;t.Price=s.Price;t.DurationMinutes=s.DurationMinutes;} }
public class MasterService(IRepository<Master> r):CrudService<Master,MasterDto,MasterInput>(r) { protected override MasterDto ToDto(Master x)=>x.ToDto(); protected override Master ToEntity(MasterInput x)=>x.ToEntity(); protected override void Copy(Master s,Master t){t.Name=s.Name;t.Specialization=s.Specialization;} }
public class AppointmentService(IRepository<Appointment> r, IRepository<Client> clients,IRepository<Service> services,IRepository<Master> masters):CrudService<Appointment,AppointmentDto,AppointmentInput>(r) {
 protected override AppointmentDto ToDto(Appointment x)=>x.ToDto(); protected override Appointment ToEntity(AppointmentInput x)=>x.ToEntity();
 protected override void Copy(Appointment s,Appointment t){t.ClientId=s.ClientId;t.ServiceId=s.ServiceId;t.MasterId=s.MasterId;t.StartAt=s.StartAt;t.Status=s.Status;}
 protected override async Task ValidateReferencesAsync(AppointmentInput x){if(await clients.GetByIdAsync(x.ClientId) is null || await services.GetByIdAsync(x.ServiceId) is null || await masters.GetByIdAsync(x.MasterId) is null) throw new ApiException(400,"Указаны несуществующие клиент, услуга или мастер.");}
}
