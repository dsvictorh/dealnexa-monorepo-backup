using BusinessLayer.Commands;
using BusinessLayer.Constants;
using BusinessLayer.Enums;
using BusinessLayer.Results;
using DataLayer.Constants;
using DataLayer.Database.Entities;
using DataLayer.Extensions;
using DataLayer.Repositories;
using Mapster;
using Meracq.Net.Sdk.Auth.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Net;

namespace BusinessLayer.Services
{
    internal class DealMilestoneService : IDealMilestoneService
    {
        private readonly IRepositoryContext _context;

        public DealMilestoneService(IRepositoryContext context)
        {
            this._context = context;
        }

        public async Task<List<DealMilestoneResult>> ListDealMilestones(AuthorizeCommand command)
        {
            var dealMilestones = await this._context.DealMilestone.Query
                    .Include(dm => dm.DealMilestoneStatus)
                    .Include(dm => dm.UpdatedByAppUser)
                    .Where(dm => dm.DealId == command.Claims.DealId)
                    .AsNoTracking()
                    .ToListAsync();

            var result = dealMilestones.Adapt<List<DealMilestoneResult>>();
            return result;
        }

        public async Task<DealMilestoneResult?> InsertDealMilestone(InsertDealMilestone command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var dealMilestone = command.Adapt<DealMilestone>();
            dealMilestone.DealId = command.Claims.DealId!.Value;
            dealMilestone.UpdatedByAppUserId = command.Claims.AppUserId;
            dealMilestone.UpdatedOn = DateTime.UtcNow;

            var nonUpdateDeal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.Claims.DealId
                    && Deals.NonUpdateStatusses.Contains(d.DealStatusId));

            if (nonUpdateDeal != null)
            {
                var forbiddenStatus = EntityValues.DealStatuses[nonUpdateDeal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal Milestones cannot be created while this deal is in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            this._context.DealMilestone.Insert(dealMilestone);
            await this._context.SaveChangesAsync();

            await this._context.Entry(dealMilestone).Reference(dm => dm.UpdatedByAppUser).LoadAsync();
            dealMilestone.DealMilestoneStatus = EntityValues.DealMilestoneStatuses[dealMilestone.DealMilestoneStatusId];

            var result = dealMilestone.Adapt<DealMilestoneResult>();
            return result;
        }

        public async Task<DealMilestoneResult?> UpdateDealMilestone(UpdateDealMilestone command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var dealMilestone = await _context.DealMilestone.Query
                .FirstOrDefaultAsync(dm => dm.Id == command.DealMilestoneId
                    && dm.DealId == command.Claims.DealId);

            if (dealMilestone == null)
            {
                return null;
            }

            var nonUpdateDeal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.Claims.DealId
                    && Deals.NonUpdateStatusses.Contains(d.DealStatusId));

            if (nonUpdateDeal != null)
            {
                var forbiddenStatus = EntityValues.DealStatuses[nonUpdateDeal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal Milestones cannot be updated while this deal is in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            command.Adapt(dealMilestone);
            dealMilestone.UpdatedByAppUserId = command.Claims.AppUserId;
            dealMilestone.UpdatedOn = DateTime.UtcNow;

            this._context.DealMilestone.Update(dealMilestone);
            await this._context.SaveChangesAsync();

            await this._context.Entry(dealMilestone).Reference(dm => dm.UpdatedByAppUser).LoadAsync();
            dealMilestone.DealMilestoneStatus = EntityValues.DealMilestoneStatuses[dealMilestone.DealMilestoneStatusId];

            var result = dealMilestone.Adapt<DealMilestoneResult>();
            return result;
        }

        public async Task<DealMilestoneResult?> DeleteDealMilestone(DeleteDealMilestone command, Dictionary<string, List<string>> forbiddenOperationMessages)
        {
            var dealMilestone = await _context.DealMilestone.Query
                .Include(dm => dm.DealMilestoneStatus)
                .Include(dm => dm.UpdatedByAppUser)
                .FirstOrDefaultAsync(dm => dm.Id == command.DealMilestoneId
                    && dm.DealId == command.Claims.DealId);

            if (dealMilestone == null)
            {
                return null;
            }

            var nonUpdateDeal = await this._context.Deal.Query
                .FirstOrDefaultAsync(d => d.Id == command.Claims.DealId
                    && Deals.NonUpdateStatusses.Contains(d.DealStatusId));

            if (nonUpdateDeal != null)
            {
                var forbiddenStatus = EntityValues.DealStatuses[nonUpdateDeal.DealStatusId];
                forbiddenOperationMessages.Add(Messages.GLOBAL_ERROR_KEY, [$"Deal Milestones cannot be deleted while this deal is in its current status: {forbiddenStatus.Name.ToLower()}"]);
                return null;
            }

            this._context.DealMilestone.Delete(dealMilestone);
            await this._context.SaveChangesAsync();

            var result = dealMilestone.Adapt<DealMilestoneResult>();
            return result;
        }
    }
}
