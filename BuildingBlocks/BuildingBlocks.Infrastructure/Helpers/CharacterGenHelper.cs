using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace BuildingBlocks.Infrastructure.Helpers
{
    public static class CharacterGenHelper 
    {
        public static async Task<string?> GenerateNextReferenceNo() 
        {
            IGetQuery? _getQuery = HttpContextHelper.Current.RequestServices.GetService(typeof(IGetQuery)) as IGetQuery;
            var data = await _getQuery.GetAsync<string>(CaseQueryConstants.GetCrmCaseReferenceNo);
            return data;
        }
    }
}
