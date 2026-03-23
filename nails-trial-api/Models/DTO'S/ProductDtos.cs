namespace nails_trial_api.Models.DTO_S
{
    public class ProductDtos
    {
        public int id_product { get; set; }

        public string product_name { get; set; } = null!;
        public IFormFile product_url_image { get; set; } = null!;
        public int id_category { get; set; }

        public int stock { get; set; }

        public decimal buyed_at { get; set; }

        public decimal sells_at { get; set; }
    }
}
