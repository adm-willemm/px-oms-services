using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Question
{
    public Guid Id { get; set; }

    public Guid QuestionnaireId { get; set; }

    public int QuestionSectionId { get; set; }

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool? IsMedia { get; set; }

    public virtual ICollection<QuestionResponse> QuestionResponses { get; } = new List<QuestionResponse>();

    public virtual QuestionSection QuestionSection { get; set; } = null!;

    public virtual Questionnaire Questionnaire { get; set; } = null!;
}
