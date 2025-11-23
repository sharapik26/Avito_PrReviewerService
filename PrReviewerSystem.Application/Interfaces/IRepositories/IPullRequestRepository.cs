using PrReviewerSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Application.Interfaces.IRepositories
{
    public interface IPullRequestRepository
    {
        Task<PullRequest?> GetByIdAsync(Guid id);

        Task<IEnumerable<PullRequest>> GetAllAsync();
        Task AddAsync(PullRequest pullRequest);

        Task UpdateAsync(PullRequest pullRequest);

        Task DeleteAsync(PullRequest pullRequest);

        Task<bool> ExistsAsync(Guid id);
    }
}
