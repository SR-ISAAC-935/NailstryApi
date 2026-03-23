using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Mvc;
using nails_trial_api.Data;
using nails_trial_api.Models;
using nails_trial_api.Models.DTO_S;

namespace nails_trial_api.Controllers.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        
        private readonly NailstryContext _context;
        private readonly ICloudinary _cloudinary;
        public ProductController(NailstryContext context, ICloudinary cloudinary)
        {
            _context = context;
            _cloudinary = cloudinary;
        }

        [HttpPost("UploadImages")]
        public async Task<IActionResult> ImagesProducts([FromForm] List<ProductDtos> Stock)
        {

            try
            {
                var SuccesProducts = new List<product>();

                foreach (var item in Stock)
                {
                    var uploadParaams = new ImageUploadParams()
                    {
                        File = new FileDescription(item.product_url_image.FileName, item.product_url_image.OpenReadStream()),
                        Folder = "products"
                    };

                    var response = _cloudinary.UploadAsync(uploadParaams);
                    Console.WriteLine($"{response.Result.PublicId}, {response.Result.SecureUrl}");
                    var newProduct = new product
                    {
                        product_name = item.product_name,
                        product_url_image = response.Result.SecureUrl.ToString(),
                        productPublicId = response.Result.PublicId,
                        id_category = item.id_category,
                        stock = item.stock,
                        buyed_at = item.buyed_at,
                        sells_at = item.sells_at
                    };

                    SuccesProducts.Add(newProduct);
                }
                _context.products.AddRange(SuccesProducts);
                await _context.SaveChangesAsync();
                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = _context.products.ToList();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
