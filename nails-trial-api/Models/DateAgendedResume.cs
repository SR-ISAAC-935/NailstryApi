using System;
using System.Collections.Generic;

namespace nails_trial_api.Models;

public partial class DateAgendedResume
{
    public int id_date { get; set; }

    public string idissuer { get; set; } = null!;

    public DateTime datereserved { get; set; }

    public decimal? total_price { get; set; }

    public int? total_duration { get; set; }

    public string? status { get; set; }

    public string? notes { get; set; }

    public DateTime? created_at { get; set; }

    public virtual ICollection<DateServiceDetail> DateServiceDetails { get; set; } = new List<DateServiceDetail>();

    public virtual AspNetUser idissuerNavigation { get; set; } = null!;
}
