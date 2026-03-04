using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IDealMilestoneService
    {
        Task<List<DealMilestoneResult>> ListDealMilestones(AuthorizeCommand command);
        Task<DealMilestoneResult?> InsertDealMilestone(InsertDealMilestone command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealMilestoneResult?> UpdateDealMilestone(UpdateDealMilestone command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealMilestoneResult?> DeleteDealMilestone(DeleteDealMilestone command, Dictionary<string, List<string>> forbiddenOperationMessages);
    }
}
