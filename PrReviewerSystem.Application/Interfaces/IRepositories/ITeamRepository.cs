using PrReviewerSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Application.Interfaces.IRepositories
{
    public interface ITeamRepository
    {
        Task<Team?> GetByIdAsync(Guid id);

        Task<IEnumerable<Team>> GetAllAsync();

        Task AddAsync(Team team);

        Task UpdateAsync(Team team);

        Task DeleteAsync(Team team);

        Task<bool> ExistsAsync(Guid id);
    }
}
