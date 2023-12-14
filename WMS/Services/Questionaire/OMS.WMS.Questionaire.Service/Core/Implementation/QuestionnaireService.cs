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

        public QuestionnaireService(IRepositoryService<BuildingBlocks.Domain.Entities.Questionnaire> repositoryService)
        {
            _repositoryService = repositoryService;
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
    }
}
