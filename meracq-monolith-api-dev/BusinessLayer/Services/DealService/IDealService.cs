using BusinessLayer.Commands;
using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IDealService
    {
        Task<List<UserDealResult>> ListUserDeals(ListUserDeals command);
        Task<WorkspaceDealResult?> GetWorkspaceDeal(GetWorkspaceDeal command);
        Task<DealResult?> InsertDeal(InsertDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealResult?> UpdateDealInfo(UpdateDealInfo command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealStatusResult?> PauseDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealStatusResult?> ResumeDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealStatusResult?> DiscontinueDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealStatusResult?> ArchiveDeal(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealProgressResult?> MoveDealToNextStage(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealProgressResult?> MoveDealToPreviousStage(TransitionDeal command, Dictionary<string, List<string>> forbiddenOperationMessages);
    }
}
