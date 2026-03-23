using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class DateServiceDetail
{
    public int id_detail { get; set; }

    public int id_date { get; set; }

    public int id_service { get; set; }

    public decimal service_price { get; set; }

    public int service_duration { get; set; }

    public int? quantity { get; set; }

    public string? notes { get; set; }

    public virtual DateAgendedResume id_dateNavigation { get; set; } = null!;

    public virtual Service id_serviceNavigation { get; set; } = null!;
}
