using Microsoft.AspNetCore.Mvc;
using ServiceApi.Dtos;
using ServiceApi.Services;
namespace ServiceApi.Controllers;
[ApiController]
public abstract class CrudController<TDto,TInput>(ICrudService<TDto,TInput> service):ControllerBase {
 [HttpGet] public async Task<ActionResult<List<TDto>>> GetAll()=>Ok(await service.GetAllAsync());
 [HttpGet("{id:int}")] public async Task<ActionResult<TDto>> Get(int id)=>Ok(await service.GetAsync(id));
 [HttpPost] public async Task<ActionResult<TDto>> Create([FromBody] TInput input){var dto=await service.CreateAsync(input); var id=(int)typeof(TDto).GetProperty("Id")!.GetValue(dto)!;return CreatedAtAction(nameof(Get),new {id},dto);}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,[FromBody] TInput input){await service.UpdateAsync(id,input);return NoContent();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){await service.DeleteAsync(id);return NoContent();}
}
[Route("api/clients")] public class ClientsController(ICrudService<ClientDto,ClientInput> service):CrudController<ClientDto,ClientInput>(service);
[Route("api/services")] public class ServicesController(ICrudService<ServiceDto,ServiceInput> service):CrudController<ServiceDto,ServiceInput>(service);
[Route("api/masters")] public class MastersController(ICrudService<MasterDto,MasterInput> service):CrudController<MasterDto,MasterInput>(service);
[Route("api/appointments")] public class AppointmentsController(ICrudService<AppointmentDto,AppointmentInput> service):CrudController<AppointmentDto,AppointmentInput>(service);
