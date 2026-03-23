using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class product
{
    public int id_product { get; set; }

    public string product_name { get; set; } = null!;

    public string product_url_image { get; set; } = null!;

    public string? productPublicId { get; set; }

    public int id_category { get; set; }

    public int stock { get; set; }

    public decimal buyed_at { get; set; }

    public decimal sells_at { get; set; }

    public virtual category id_categoryNavigation { get; set; } = null!;
}
