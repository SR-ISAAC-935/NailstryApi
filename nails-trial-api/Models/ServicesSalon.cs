using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class ServicesSalon
{
    public int IdServices { get; set; }

    public int IdCategory { get; set; }

    public string ServicesName { get; set; } = null!;

    public string ServicesUrlImage { get; set; } = null!;

    public string PublicId { get; set; } = null!;

    public decimal prices { get; set; }

    public TimeOnly duration { get; set; }

    public virtual categoriesService IdCategoryNavigation { get; set; } = null!;
}
