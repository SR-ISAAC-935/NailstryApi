using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class category
{
    public int id_category { get; set; }

    public string category_name { get; set; } = null!;

    public virtual ICollection<product> products { get; set; } = new List<product>();
}
