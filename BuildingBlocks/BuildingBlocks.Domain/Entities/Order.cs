using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Order
{
    public Guid Id { get; set; }

    public int RetailerId { get; set; }

    public string? TellerId { get; set; }

    public string? TerminalId { get; set; }

    public string? Comments { get; set; }

    public int OrderStatusId { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus OrderStatus { get; set; } = null!;
}
