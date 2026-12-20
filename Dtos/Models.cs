using System.ComponentModel.DataAnnotations;
namespace ServiceApi.Dtos;
public record ClientDto(int Id, string Name, string Phone);
public record ServiceDto(int Id, string Name, decimal Price, int DurationMinutes);
public record MasterDto(int Id, string Name, string Specialization);
public record AppointmentDto(int Id, int ClientId, int ServiceId, int MasterId, DateTime StartAt, string Status);
public class ClientInput { [Required, StringLength(100)] public string Name { get; set; } = ""; [Required, StringLength(20)] public string Phone { get; set; } = ""; }
public class ServiceInput { [Required, StringLength(100)] public string Name { get; set; } = ""; [Range(0.01, 99999999.99)] public decimal Price { get; set; } [Range(1, 1440)] public int DurationMinutes { get; set; } }
public class MasterInput { [Required, StringLength(100)] public string Name { get; set; } = ""; [Required, StringLength(100)] public string Specialization { get; set; } = ""; }
public class AppointmentInput { [Range(1, int.MaxValue)] public int ClientId { get; set; } [Range(1, int.MaxValue)] public int ServiceId { get; set; } [Range(1, int.MaxValue)] public int MasterId { get; set; } [Required] public DateTime? StartAt { get; set; } [Required, StringLength(50)] public string Status { get; set; } = ""; }
public static class MappingExtensions {
 public static ClientDto ToDto(this Client x) => new(x.Id,x.Name,x.Phone);
 public static ServiceDto ToDto(this Service x) => new(x.Id,x.Name,x.Price,x.DurationMinutes);
 public static MasterDto ToDto(this Master x) => new(x.Id,x.Name,x.Specialization);
 public static AppointmentDto ToDto(this Appointment x) => new(x.Id,x.ClientId,x.ServiceId,x.MasterId,x.StartAt,x.Status);
 public static Client ToEntity(this ClientInput x) => new(){Name=x.Name.Trim(),Phone=x.Phone.Trim()};
 public static Service ToEntity(this ServiceInput x) => new(){Name=x.Name.Trim(),Price=x.Price,DurationMinutes=x.DurationMinutes};
 public static Master ToEntity(this MasterInput x) => new(){Name=x.Name.Trim(),Specialization=x.Specialization.Trim()};
 public static Appointment ToEntity(this AppointmentInput x) => new(){ClientId=x.ClientId,ServiceId=x.ServiceId,MasterId=x.MasterId,StartAt=x.StartAt!.Value,Status=x.Status.Trim()};
}
