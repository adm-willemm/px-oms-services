using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class QuestionResponse
{
    public Guid Id { get; set; }

    public Guid QuestionnaireId { get; set; }

    public Guid QuestionId { get; set; }

    public Guid JobCardId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual QuestionnaireResponse QuestionnaireResponse { get; set; } = null!;
}
