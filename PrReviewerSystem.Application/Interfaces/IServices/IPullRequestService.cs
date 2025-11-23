using PrReviewerSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Application.Interfaces.IServices
{
    public interface IPullRequestService
    {
        Task<PullRequestDTO?> GetByIdAsync(Guid id);

        Task<IEnumerable<PullRequestDTO>> GetAllAsync();

        Task<PullRequestDTO> CreateAsync(string title, Guid authorId);

        Task<PullRequestDTO> UpdateAsync(Guid id, string title);

        Task DeleteAsync(Guid id);

        Task AssignReviewersAsync(Guid pullRequestId, List<Guid> reviewerIds);

        Task ChangeStatusAsync(Guid pullRequestId, string status);
    }
}
