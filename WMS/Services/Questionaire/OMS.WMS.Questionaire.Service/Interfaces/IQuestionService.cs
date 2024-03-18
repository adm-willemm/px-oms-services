using Azure;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
namespace OMS.WMS.Questionnaire.Service.Interfaces
{
    public interface IQuestionService
    {
        Task<PageData<BuildingBlocks.Domain.Entities.Question>> GetAllQuestions(PaginationModel Pagination, Data.Filters.GetQuestionFilter filter, CancellationToken token = default);
        Task<BuildingBlocks.Domain.Entities.Question> GetQuestionById(Guid questionId);
        Task<Question> CreateQuestion(Question question);
        Task<bool> UpdateQuestion(Question question);
        Task<bool> DeleteQuestion(Question question);
        Task<IEnumerable<Question>> GetQuestionsByQuestionnaireId(Guid questionnaireId);
        Task<IEnumerable<QuestionResponse>> GetQuestionResponses(Guid questionId);
        Task<QuestionResponse> CreateQuestionResponse(QuestionResponse questionResponse);
        Task<IEnumerable<QuestionResponse>> CreateQuestionResponses(IEnumerable<QuestionResponse> questionResponses);
        Task<IEnumerable<QuestionResponse>> GetQuestionResponses(Guid createdBy, Guid jobCardId);
    }
}