using BusinessLayer.Commands;
using BusinessLayer.Results;
using DataLayer.Database.Entities;
using System.Linq.Expressions;

namespace BusinessLayer.Services
{
    public interface IDealTaskService
    {
        Task<List<DealTaskResult>> ListDealTasks(AuthorizeCommand command);
        Task<DealTaskResult?> InsertDealTask(InsertDealTask command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealTaskResult?> UpdateDealTask(UpdateDealTask command, Dictionary<string, List<string>> forbiddenOperationMessages);
        Task<DealTaskResult?> DeleteDealTask(DeleteDealTask command, Dictionary<string, List<string>> forbiddenOperationMessages);
    }
}
