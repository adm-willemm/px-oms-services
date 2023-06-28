using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Questionnaire
{
    public Guid Id { get; set; }

    public int JobCardTypeId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual JobCardType JobCardType { get; set; } = null!;

    public virtual ICollection<QuestionSection> QuestionSections { get; } = new List<QuestionSection>();

    public virtual ICollection<QuestionnaireResponse> QuestionnaireResponses { get; } = new List<QuestionnaireResponse>();

    public virtual ICollection<Question> Questions { get; } = new List<Question>();
}
