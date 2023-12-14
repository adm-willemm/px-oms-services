

namespace OMS.WMS.Questionnaire.Data.Requests;

public class GetQuestionnaireRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetQuestionnaireFilter Filter { get; set; } = new Filters.GetQuestionnaireFilter();
}
