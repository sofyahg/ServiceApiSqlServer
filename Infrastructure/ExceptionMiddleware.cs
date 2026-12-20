using Microsoft.AspNetCore.Mvc;
namespace ServiceApi.Infrastructure;
public class ExceptionMiddleware(RequestDelegate next,ILogger<ExceptionMiddleware> logger) {
 public async Task InvokeAsync(HttpContext context) { try { await next(context); } catch(Exception ex) { if(context.Response.HasStarted) throw; int status=ex is ApiException known ? known.StatusCode : 500; if(status==500) logger.LogError(ex,"Unhandled request error"); context.Response.Clear(); context.Response.StatusCode=status; context.Response.ContentType="application/problem+json"; var problem=new ProblemDetails{Status=status,Title=status switch{400=>"Bad Request",404=>"Not Found",409=>"Conflict",_=>"Internal Server Error"},Detail=status==500?"Произошла ошибка сервера.":ex.Message,Instance=context.Request.Path}; problem.Extensions["traceId"]=context.TraceIdentifier; await System.Text.Json.JsonSerializer.SerializeAsync(context.Response.Body,problem,new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)); } }
}

