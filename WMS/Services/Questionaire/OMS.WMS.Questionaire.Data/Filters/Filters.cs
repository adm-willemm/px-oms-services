
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Questionnaire.Data.Filters;

public class GetQuestionnaireFilter
{
    public Guid? QuestionnaireId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;    
    public int? JobCardTypeId { get; set; } = null;       

    public bool MustApplyFilter()
    {
        return
            this.QuestionnaireId.HasValue && (this.QuestionnaireId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.JobCardTypeId.HasValue;
    }
}

public class GetQuestionFilter
{
    public Guid? QuestionId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;
    public int? SectionId { get; set; } = null;

    public bool MustApplyFilter()
    {
        return
            this.QuestionId.HasValue && (this.QuestionId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.SectionId.HasValue;
    }
}
