using PrReviewerSystem.Application.DTOs;
using PrReviewerSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Application.Interfaces.IServices
{
    public interface ITeamService
    {
        Task<TeamDTO?> GetByIdAsync(Guid id);

        Task<IEnumerable<TeamDTO>> GetAllAsync();

        Task<TeamDTO> CreateAsync(string name, List<UserDTO> members);

        Task<TeamDTO> UpdateAsync(Guid id, string name);

        Task DeleteAsync(Guid id);
    }
}
