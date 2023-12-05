using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class PersonAddress
{
    public Guid PersonId { get; set; }

    public Guid AddressId { get; set; }
}
