using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Mvc;
using nails_trail.Models.Dtos;
using nails_trial_api.Data;
using nails_trial_api.Models;
using nails_trial_api.Models.DTO_S;

namespace nails_trial_api.Controllers.Services
{
	[Route("api/[controller]")]
	[ApiController]
	public class ServicesController : Controller
    {
        private readonly NailstryContext _context;
        private readonly ICloudinary _cloudinary;
		public ServicesController(NailstryContext context, ICloudinary cloudinary) {
            _context= context;
            _cloudinary = cloudinary;
		}
        [HttpPost("CrearServicios")]
        public async Task<IActionResult> CrearServicios([FromForm] List<ServicesSalonDTO> Services)
        {

            try {
                var SuccessServices = new List<ServicesSalon>();

                foreach (var item in Services)
                {
                    var UploadParams = new ImageUploadParams()
                    {
                        File = new FileDescription(item.ServicesUrlImage.FileName, item.ServicesUrlImage.OpenReadStream()),
                        Folder= "Servicios"
					};
                    var response= _cloudinary.UploadAsync(UploadParams);
                    var NewServices = new ServicesSalon()
                    {
                        IdCategory = item.IdCategory,
                        ServicesName = item.ServicesName,
                        ServicesUrlImage = response.Result.SecureUrl.AbsoluteUri,
                        PublicId = response.Result.PublicId,
                        prices = item.prices,
                        duration = item.duration
                    };
                    SuccessServices.Add(NewServices);
				}
                _context.ServicesSalons.AddRange(SuccessServices);
                await _context.SaveChangesAsync();
				return Ok();
			}
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
			}

			
		}
    }
}
