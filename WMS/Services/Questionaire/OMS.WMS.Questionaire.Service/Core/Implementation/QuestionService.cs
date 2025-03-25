using Azure;
using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.Data;
using OMS.WMS.Questionnaire.Data.Filters;
using OMS.WMS.Questionnaire.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Questionnaire.Service.Core.Implementation
{
    public class QuestionService : IQuestionService
    {
        private readonly OMSWMSDbContext _context;
        private readonly IRepositoryService<Question> _repositoryService;  
        private readonly IRepositoryService<Response> _responseService;
        private readonly IRepositoryService<QuestionResponse> _questionResponseService;

        public QuestionService(OMSWMSDbContext context, IRepositoryService<Question> repositoryService,
            IRepositoryService<Response> responseService, IRepositoryService<QuestionResponse> questionResponseService)
        {
            _repositoryService = repositoryService;
            _context = context;
            _responseService = responseService;
            _questionResponseService = questionResponseService;
        }
        public async Task<PageData<Question>> GetAllQuestions(PaginationModel Pagination, GetQuestionFilter filter, CancellationToken token = default)
        {
            Expression<Func<BuildingBlocks.Domain.Entities.Question, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(
                                    Pagination, query_filter,
                                    query => query.ExtendQuestionIncludes(),
                                    Pagination.SortBy, token);
        }


        private static Expression<Func<Question, bool>> BuildFilterParams(GetQuestionFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            //if (filter == null)
            //    return null;

            Expression<Func<Question, bool>> predicate = e => true;

            if (filter.QuestionId.HasValue && filter.QuestionId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.Id == filter.QuestionId.Value);
            }

            if (filter.SectionId.HasValue && filter.SectionId.Value > 0)
            {
                predicate = predicate.And(e => e.QuestionSection.Id == filter.SectionId.Value);
            }
           

            return predicate;
        }

        public async Task<Question> GetQuestionById(Guid questionId) 
            => await _repositoryService.GetByKeyAsync(filter: e => e.Id == questionId);       

        public async Task<Question> CreateQuestion(Question question)
        {
            if (question == null)
                throw new ArgumentNullException(nameof(question));

            question.Id = Guid.NewGuid();

            await _context.Questions.AddAsync(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<bool> UpdateQuestion(Question question)
        {
            if (question == null)
                throw new ArgumentNullException(nameof(question));

            _context.Questions.Update(question);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteQuestion(Question question)
        {
            if (question == null)
                throw new ArgumentNullException(nameof(question));

            question.IsDeleted = true;            
            _context.Questions.Update(question);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Question>> GetQuestionsByQuestionnaireId(Guid questionnaireId)
            => await _repositoryService.GetAsync(filter: e => e.QuestionnaireId == questionnaireId);

        public async Task<IEnumerable<QuestionResponse>> GetQuestionResponses(Guid questionId)
        {
            var question = await _repositoryService.GetByKeyAsync(x => x.Id == questionId);
            return  question.QuestionResponses.ToList();
        }

        public async Task<QuestionResponse> CreateQuestionResponse(QuestionResponse questionResponse)
        {
            if (questionResponse == null)
                throw new ArgumentNullException(nameof(questionResponse));

            questionResponse.Id = Guid.NewGuid();

            await _context.QuestionResponses.AddAsync(questionResponse);
            await _context.SaveChangesAsync();
            return questionResponse;
        }

        public async Task<IEnumerable<QuestionResponse>> CreateQuestionResponses(List<QuestionResponse> questionResponses)
        {
           
            
            if (questionResponses != null && questionResponses!.Count() > 0)
            {
                               
                try
                {
                    QuestionnaireResponse response = new QuestionnaireResponse();
                    response.JobCardId = questionResponses.First().JobCardId;
                    response.QuestionnaireId = questionResponses.First().QuestionnaireId;
                    foreach (var item in questionResponses)
                    {
                        item.QuestionnaireResponse = response;
                        break;
                    }

                    if (!_context.QuestionnaireResponses.Contains(response))
                    {
                        await _context.QuestionResponses.AddRangeAsync(questionResponses!);
                        
                    }
                    else
                    {
                        _context.QuestionResponses.UpdateRange(questionResponses);
                    }
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                }
            }
            return questionResponses!;
        }

        public async Task<IEnumerable<QuestionResponse>> GetQuestionResponses(Guid createdBy, Guid jobCardId)
        {
            var question = await _questionResponseService.GetAsync(x => x.CreatedBy == createdBy && x.JobCardId == jobCardId);
            return question.ToList();
        }
    }
}
