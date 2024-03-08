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
    public class QuestionnaireService : IQuestionnaireService
    {
        private readonly OMSWMSDbContext _context;

        private readonly IRepositoryService<BuildingBlocks.Domain.Entities.Questionnaire> _repositoryService;
        private readonly IRepositoryService<QuestionSection> _questionSectionRespository;

        public QuestionnaireService(OMSWMSDbContext context,
            IRepositoryService<BuildingBlocks.Domain.Entities.Questionnaire> repositoryService,
            IRepositoryService<QuestionSection> questionSectionRespository)
        {
            _context = context;
            _repositoryService = repositoryService;
            _questionSectionRespository = questionSectionRespository;
        }
        public async Task<PageData<BuildingBlocks.Domain.Entities.Questionnaire>> GetAllQuestionnaires(PaginationModel Pagination, GetQuestionnaireFilter filter, CancellationToken token = default)
        {
            Expression<Func<BuildingBlocks.Domain.Entities.Questionnaire, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(
                                    Pagination, query_filter,
                                    query => query.ExtendQuestionnaireIncludes(),
                                    Pagination.SortBy, token);
        }


        private static Expression<Func<BuildingBlocks.Domain.Entities.Questionnaire, bool>> BuildFilterParams(GetQuestionnaireFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            //if (filter == null)
            //    return null;

            Expression<Func<BuildingBlocks.Domain.Entities.Questionnaire, bool>> predicate = e => true;

            if (filter.QuestionnaireId.HasValue && filter.QuestionnaireId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.Id == filter.QuestionnaireId.Value);
            }

            if (filter.JobCardTypeId.HasValue && filter.JobCardTypeId.Value > 0)
            {
                predicate = predicate.And(e => e.Id == filter.QuestionnaireId.Value);
            }
           

            return predicate;
        }

        public async Task<BuildingBlocks.Domain.Entities.Questionnaire> GetQuestionnaireById(Guid questionnaireId) 
            => await _repositoryService.GetByKeyAsync(filter: e => e.Id == questionnaireId);

        public async Task<BuildingBlocks.Domain.Entities.Questionnaire> CreateQuestionnaire(BuildingBlocks.Domain.Entities.Questionnaire questionnaire)
        {
            if (questionnaire == null)
                throw new ArgumentNullException(nameof(questionnaire));

            questionnaire.Id = Guid.NewGuid();

            await _context.Questionnaires.AddAsync(questionnaire);
            await _context.SaveChangesAsync();
            return questionnaire;
        }

        public async Task<bool> UpdateQuestionnaire(BuildingBlocks.Domain.Entities.Questionnaire questionnaire)
        {
            if (questionnaire == null)
                throw new ArgumentNullException(nameof(questionnaire));

            _context.Questionnaires.Update(questionnaire);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteQuestionnaire(BuildingBlocks.Domain.Entities.Questionnaire questionnaire)
        {
            if (questionnaire == null)
                throw new ArgumentNullException(nameof(questionnaire));

            questionnaire.IsDeleted = true;
            _context.Questionnaires.Update(questionnaire);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<QuestionSection> CreateQuestionnaireSection(QuestionSection questionSection)
        {
            if (questionSection == null)
                throw new ArgumentNullException(nameof(questionSection));

            await _context.QuestionSections.AddAsync(questionSection);
            await _context.SaveChangesAsync();
            return questionSection;
        }

        public async Task<IEnumerable<QuestionSection>> GetQuestionnaireSections(Guid questionnaireId)
            => await _questionSectionRespository.GetAsync(filter: e => e.QuestionnaireId == questionnaireId);

        public async Task<IEnumerable<BuildingBlocks.Domain.Entities.Questionnaire>> GetQuestionnairesByJobCardTypeId(int jobCardTypeId)
            => await _repositoryService.GetAsync(filter: e => e.JobCardTypeId == jobCardTypeId);
    }
}
