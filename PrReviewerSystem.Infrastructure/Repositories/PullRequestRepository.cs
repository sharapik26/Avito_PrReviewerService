using PrReviewerSystem.Application.Interfaces.IRepositories;
using PrReviewerSystem.Domain.Entities;
using PrReviewerSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace PrReviewerSystem.Infrastructure.Repositories
{
    public class PullRequestRepository : IPullRequestRepository
    {
        private readonly AppDbContext _context;

        public PullRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PullRequest?> GetByIdAsync(Guid id)
        {
            return await _context.PullRequests
                                 .Include(pr => pr.Author)
                                 .Include(pr => pr.ReviewTeam)
                                     .ThenInclude(t => t.Members)
                                 .Include(pr => pr.AssignedReviewers)
                                 .FirstOrDefaultAsync(pr => pr.Id == id);
        }

        public async Task<IEnumerable<PullRequest>> GetAllAsync()
        {
            return await _context.PullRequests
                                 .Include(pr => pr.Author)
                                 .Include(pr => pr.ReviewTeam)
                                     .ThenInclude(t => t.Members)
                                 .Include(pr => pr.AssignedReviewers)
                                 .ToListAsync();
        }

        public async Task AddAsync(PullRequest pr)
        {
            await _context.PullRequests.AddAsync(pr);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PullRequest pr)
        {
            _context.PullRequests.Update(pr);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(PullRequest pr)
        {
            _context.PullRequests.Remove(pr);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.PullRequests.AnyAsync(pr => pr.Id == id);
        }
    }
}
