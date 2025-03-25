using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
namespace OMS.WMS.Questionnaire.Service.Interfaces
{
    public interface IQuestionnaireService
    {
        Task<PageData<BuildingBlocks.Domain.Entities.Questionnaire>> GetAllQuestionnaires(PaginationModel Pagination, Data.Filters.GetQuestionnaireFilter filter, CancellationToken token = default);        
        Task<BuildingBlocks.Domain.Entities.Questionnaire> GetQuestionnaireById(Guid questionnaireId);
        Task<BuildingBlocks.Domain.Entities.Questionnaire> CreateQuestionnaire(BuildingBlocks.Domain.Entities.Questionnaire questionnaire);
        Task<bool> UpdateQuestionnaire(BuildingBlocks.Domain.Entities.Questionnaire questionnaire);
        Task<bool> DeleteQuestionnaire(BuildingBlocks.Domain.Entities.Questionnaire questionnaire);
        Task<QuestionSection> CreateQuestionnaireSection(QuestionSection questionSection);
        Task<IEnumerable<QuestionSection>> GetQuestionnaireSections(Guid questionnaireId);
        Task<IEnumerable<BuildingBlocks.Domain.Entities.Questionnaire>> GetQuestionnairesByJobCardTypeId(int jobCardTypeId);
    }
}