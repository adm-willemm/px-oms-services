using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class QuestionnaireResponse
{
    public Guid QuestionnaireId { get; set; }

    public Guid JobCardId { get; set; }

    public virtual JobCard JobCard { get; set; } = null!;

    public virtual ICollection<QuestionResponse> QuestionResponses { get; } = new List<QuestionResponse>();

    public virtual Questionnaire Questionnaire { get; set; } = null!;
}
