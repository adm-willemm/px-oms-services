using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class JobCardOperatingTime
{
    public Guid JobCardId { get; set; }

    public int JobCardStatusId { get; set; }

    public DateTimeOffset RecordedAt { get; set; }

    public string OdometerReading { get; set; } = null!;

    public string GPSCoOrdinates { get; set; } = null!;

    public virtual JobCard JobCard { get; set; } = null!;

    public virtual JobCardStatus JobCardStatus { get; set; } = null!;
}
