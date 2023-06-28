using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class PushNotification
{
    public Guid Id { get; set; }

    public int EventTypeId { get; set; }

    public int PushNotificationTypeId { get; set; }

    public Guid UserId { get; set; }

    public string MessageTitle { get; set; } = null!;

    public string MessageContent { get; set; } = null!;

    public bool Sent { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual PushNotificationType PushNotificationType { get; set; } = null!;
}
