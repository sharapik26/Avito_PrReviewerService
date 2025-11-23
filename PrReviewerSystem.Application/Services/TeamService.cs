using PrReviewerSystem.Application.DTOs;
using PrReviewerSystem.Application.Interfaces.IRepositories;
using PrReviewerSystem.Application.Interfaces.IServices;
using PrReviewerSystem.Domain.Entities;
using PrReviewerSystem.Domain.Exceptions;

namespace PrReviewerSystem.Application.Services
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<TeamDTO> GetByIdAsync(Guid id)
        {
            var team = await _teamRepository.GetByIdAsync(id);
            if (team == null)
                throw new TeamNotFoundException(id);

            return new TeamDTO
            {
                Id = team.Id,
                Name = team.Name,
                Members = team.Members.Select(m => new UserDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    IsActive = m.IsActive
                }).ToList()
            };
        }

        public async Task<IEnumerable<TeamDTO>> GetAllAsync()
        {
            var teams = await _teamRepository.GetAllAsync();

            return teams.Select(team => new TeamDTO
            {
                Id = team.Id,
                Name = team.Name,
                Members = team.Members.Select(m => new UserDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    IsActive = m.IsActive
                }).ToList()
            });
        }

        public async Task<TeamDTO> CreateAsync(string name, List<UserDTO> members)
        {
            if (members == null || members.Count == 0)
                throw new TeamMustHaveMembersException();
            var domainMembers = members.Select(m => new User(m.Name, m.IsActive)).ToList();
            var team = new Team(name, domainMembers);
            await _teamRepository.AddAsync(team);
            return new TeamDTO
            {
                Id = team.Id,
                Name = team.Name,
                Members = team.Members.Select(m => new UserDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    IsActive = m.IsActive
                }).ToList()
            };
        }

        public async Task<TeamDTO> UpdateAsync(Guid id, string name)
        {
            var team = await _teamRepository.GetByIdAsync(id);
            if (team == null)
                throw new TeamNotFoundException(id);
            team.Rename(name);
            await _teamRepository.UpdateAsync(team);
            return new TeamDTO
            {
                Id = team.Id,
                Name = team.Name,
                Members = team.Members.Select(m => new UserDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    IsActive = m.IsActive
                }).ToList()
            };
        }
        public async Task DeleteAsync(Guid id)
        {
            var team = await _teamRepository.GetByIdAsync(id);
            if (team == null)
                throw new TeamNotFoundException(id);
            await _teamRepository.DeleteAsync(team);
        }
    }
}
