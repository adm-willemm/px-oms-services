using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CURR_ACTIVE_USER
{
    public string? User_UserId { get; set; }

    public string? User_LastName { get; set; }

    public string? User_FirstName { get; set; }

    public string? User_Team { get; set; }

    public string? User_Profile { get; set; }

    public string? User_EmailAddress { get; set; }

    public string? User_Resource { get; set; }

    public string? user_EmployeeCode { get; set; }

    public string? user_WarehouseCode { get; set; }

    public string? Count { get; set; }
}
