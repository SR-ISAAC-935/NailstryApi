using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class Service
{
    public int id_service { get; set; }

    public string service_name { get; set; } = null!;

    public string? description { get; set; }

    public decimal price { get; set; }

    public int duration { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public virtual ICollection<DateServiceDetail> DateServiceDetails { get; set; } = new List<DateServiceDetail>();
}
