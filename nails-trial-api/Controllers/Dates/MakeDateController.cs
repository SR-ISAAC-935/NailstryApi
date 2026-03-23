using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nails_trail.Models.Dtos;
using nails_trial_api.Data;


namespace nails_trial_api.Controllers.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class MakeDateController : Controller
    {
        public readonly NailstryContext _context;
        public readonly UserManager<IdentityUser> _userManager;

        public MakeDateController(NailstryContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;

        }
        [HttpGet("fechas_disponibles")]
        public async Task<JsonResult> GetHorasOcupadas(DateTime fecha)
        {
            var horasOcupadas = await _context.DateAgendedResumes
                .AsNoTracking()
                .Where(c => c.datereserved.Date == fecha.Date && c.status != "Cancelada")
                .Select(c => new
                {
                    Hora = c.datereserved.ToString("yyyy-MM-ddTHH:mm"),
                    Fin = c.datereserved.AddMinutes(c.total_duration ?? 0).ToString("yyyy-MM-ddTHH:mm"),
                    Duracion = c.total_duration ?? 0
                })
                .ToListAsync();

            return Json(horasOcupadas);
        }

        [HttpGet("servicios")]
        public async Task<IActionResult> GetServicios()
        {
            var servicios = await _context.Services
                .AsNoTracking()  // ✅ Optimización
                .Where(s => s.is_active == true)
                .OrderBy(s => s.service_name)
                .Select(s => new { s.id_service, s.service_name, s.price, s.duration })
                .ToListAsync();

            if (!servicios.Any())
                return NotFound(new { message = "No hay servicios disponibles" });

            return Ok(servicios);
        }

        // POST: Crear nueva cita OPTIMIZADA
        [HttpPost]
        public async Task<JsonResult> CrearCita([FromBody] CreateCitaDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (dto.Services == null || !dto.Services.Any())
                {
                    return Json(new { success = false, message = "Debes seleccionar al menos un servicio" });
                }

                var userId = _userManager.GetUserId(User);

                // PASO 1: Una sola consulta para servicios + cálculo totales
                var serviciosConQty = await _context.Services
                    .AsNoTracking()
                    .Where(s => dto.Services.Select(x => x.IdService).Contains(s.id_service) && s.is_active == true)
                    .Select(s => new
                    {
                        s.id_service,
                        s.price,
                        s.duration,
                        Quantity = dto.Services.First(x => x.IdService == s.id_service).Quantity
                    })
                    .ToListAsync();

                if (serviciosConQty.Count != dto.Services.Count)
                {
                    return Json(new { success = false, message = "Algunos servicios no están disponibles" });
                }

                decimal totalPrice = serviciosConQty.Sum(x => x.price * x.Quantity);
                int totalDuration = serviciosConQty.Sum(x => x.duration * x.Quantity);

                var inicioNueva = dto.DateReserved;
                var finNueva = inicioNueva.AddMinutes(totalDuration);

                // PASO 2: Verificar solapamientos reales (rango completo)
                var solapa = await _context.DateAgendedResumes
                    .AsNoTracking()
                    .AnyAsync(c =>
                        c.datereserved.Date == inicioNueva.Date &&
                        c.status != "Cancelada" &&
                        c.datereserved < finNueva &&
                        inicioNueva < c.datereserved.AddMinutes(c.total_duration ?? 0)
                    );

                if (solapa)
                {
                    return Json(new { success = false, message = "No hay disponibilidad en ese horario (solapamiento detectado)" });
                }

                // PASO 3: Crear todas las entidades en memoria
                var nuevaCita = new Models.DateAgendedResume
                {
                    idissuer = userId!,
                    datereserved = inicioNueva,
                    total_price = totalPrice,
                    total_duration = totalDuration,
                    status = "Pendiente",
                    notes = dto.Notes,
                    created_at = DateTime.Now
                };

                _context.DateAgendedResumes.Add(nuevaCita);

                var detalles = serviciosConQty.Select(svc => new Models.DateServiceDetail
                {
                    id_date = nuevaCita.id_date, // EF Core asignará ID después de SaveChanges
                    id_service = svc.id_service,
                    service_price = svc.price,
                    service_duration = svc.duration,
                    quantity = svc.Quantity
                }).ToList();

                _context.DateServiceDetails.AddRange(detalles);

                // PASO 4: UNA SOLA SaveChanges
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new
                {
                    success = true,
                    message = "Cita agendada exitosamente",
                    idCita = nuevaCita.id_date,
                    fecha = nuevaCita.datereserved.ToString("dd/MM/yyyy HH:mm"),
                    totalPrice,
                    totalDuration
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}
