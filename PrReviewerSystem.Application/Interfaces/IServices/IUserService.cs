using PrReviewerSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Application.Interfaces.IServices
{
    public interface IUserService
    {
        Task<UserDTO?> GetByIdAsync(Guid id);

        Task<IEnumerable<UserDTO>> GetAllAsync();

        Task<UserDTO> CreateAsync(string name, bool isActive);

        Task<UserDTO> UpdateAsync(Guid id, string name, bool isActive);

        Task DeleteAsync(Guid id);
    }
}
