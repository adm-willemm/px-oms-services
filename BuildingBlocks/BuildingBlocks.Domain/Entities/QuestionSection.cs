using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class QuestionSection
{
    public int Id { get; set; }

    public Guid QuestionnaireId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Questionnaire Questionnaire { get; set; } = null!;

    public virtual ICollection<Question> Questions { get; } = new List<Question>();
}
