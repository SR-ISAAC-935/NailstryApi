namespace nails_trial_api.Models.DTO_S
{
    public class ServicesSalonDTO
    {
		public int IdServices { get; set; }

		public int IdCategory { get; set; } 

		public string ServicesName { get; set; } = null!;

		public IFormFile ServicesUrlImage { get; set; } = null!;

		public decimal prices { get; set; }

		public TimeOnly duration { get; set; }
	}
}
