using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class categoriesService
{
    public int IdCategory { get; set; }

    public string CategoryServiceName { get; set; } = null!;

    public virtual ICollection<ServicesSalon> ServicesSalons { get; set; } = new List<ServicesSalon>();
}
