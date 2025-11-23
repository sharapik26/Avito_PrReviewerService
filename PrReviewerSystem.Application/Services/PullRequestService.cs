using PrReviewerSystem.Application.DTOs;
using PrReviewerSystem.Application.Interfaces.IRepositories;
using PrReviewerSystem.Application.Interfaces.IServices;
using PrReviewerSystem.Domain.Entities;
using PrReviewerSystem.Domain.Exceptions;
using PrReviewerSystem.Domain.Enums;
using static PrReviewerSystem.Domain.Enums.Status;

namespace PrReviewerSystem.Application.Services
{
    public class PullRequestService : IPullRequestService
    {
        private readonly IPullRequestRepository _prRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IUserRepository _userRepository;

        public PullRequestService(
            IPullRequestRepository prRepository,
            IUserRepository userRepository,
            ITeamRepository teamRepository)
        {
            _prRepository = prRepository;
            _userRepository = userRepository;
            _teamRepository = teamRepository;
        }

        public async Task<PullRequestDTO?> GetByIdAsync(Guid prId)
        {
            var pr = await _prRepository.GetByIdAsync(prId);
            if (pr == null)
                throw new ArgumentException($"Pull Request with ID {prId} not found.");

            return new PullRequestDTO
            {
                Id = pr.Id,
                Title = pr.Title,
                Status = pr.Status,
                Author = new UserDTO
                {
                    Id = pr.Author.Id,
                    Name = pr.Author.Name,
                    IsActive = pr.Author.IsActive
                },
                ReviewTeam = new TeamDTO
                {
                    Id = pr.ReviewTeam.Id,
                    Name = pr.ReviewTeam.Name,
                    Members = pr.ReviewTeam.Members.Select(m => new UserDTO
                    {
                        Id = m.Id,
                        Name = m.Name,
                        IsActive = m.IsActive
                    }).ToList()
                },
                AssignedReviewers = pr.AssignedReviewers.Select(r => new UserDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive
                }).ToList()
            };
        }
        public async Task<IEnumerable<PullRequestDTO>> GetAllAsync()
        {
            var prs = await _prRepository.GetAllAsync();
            return prs.Select(pr => new PullRequestDTO
            {
                Id = pr.Id,
                Title = pr.Title,
                Status = pr.Status,
                Author = new UserDTO
                {
                    Id = pr.Author.Id,
                    Name = pr.Author.Name,
                    IsActive = pr.Author.IsActive
                },
                ReviewTeam = new TeamDTO
                {
                    Id = pr.ReviewTeam.Id,
                    Name = pr.ReviewTeam.Name,
                    Members = pr.ReviewTeam.Members.Select(m => new UserDTO
                    {
                        Id = m.Id,
                        Name = m.Name,
                        IsActive = m.IsActive
                    }).ToList()
                },
                AssignedReviewers = pr.AssignedReviewers.Select(r => new UserDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive
                }).ToList()
            });
        }
        public async Task<PullRequestDTO> CreateAsync(string title, Guid authorId)
        {
            var author = await _userRepository.GetByIdAsync(authorId);
            if (author == null)
                throw new UserNotFoundException(authorId);
            if (!author.IsActive)
                throw new UserInactiveException(authorId);
            var reviewTeam = (await _teamRepository.GetAllAsync())
                             .FirstOrDefault(t => t.Members.Any(m => m.Id == authorId));
            if (reviewTeam == null)
                throw new TeamNotFoundException(Guid.Empty);
            var pr = new PullRequest(title, author, reviewTeam, new List<User>());
            await _prRepository.AddAsync(pr);
            return new PullRequestDTO
            {
                Id = pr.Id,
                Title = pr.Title,
                Status = pr.Status,
                Author = new UserDTO
                {
                    Id = pr.Author.Id,
                    Name = pr.Author.Name,
                    IsActive = pr.Author.IsActive
                },
                ReviewTeam = new TeamDTO
                {
                    Id = pr.ReviewTeam.Id,
                    Name = pr.ReviewTeam.Name,
                    Members = pr.ReviewTeam.Members.Select(m => new UserDTO
                    {
                        Id = m.Id,
                        Name = m.Name,
                        IsActive = m.IsActive
                    }).ToList()
                },
                AssignedReviewers = pr.AssignedReviewers.Select(r => new UserDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive
                }).ToList()
            };
        }
        public async Task<PullRequestDTO> UpdateAsync(Guid id, string title)
        {
            var pr = await _prRepository.GetByIdAsync(id);
            if (pr == null)
                throw new PullRequestNotFoundException(id);
            pr.Rename(title);
            await _prRepository.UpdateAsync(pr);
            return new PullRequestDTO
            {
                Id = pr.Id,
                Title = pr.Title,
                Status = pr.Status,
                Author = new UserDTO
                {
                    Id = pr.Author.Id,
                    Name = pr.Author.Name,
                    IsActive = pr.Author.IsActive
                },
                ReviewTeam = new TeamDTO
                {
                    Id = pr.ReviewTeam.Id,
                    Name = pr.ReviewTeam.Name,
                    Members = pr.ReviewTeam.Members.Select(m => new UserDTO
                    {
                        Id = m.Id,
                        Name = m.Name,
                        IsActive = m.IsActive
                    }).ToList()
                },
                AssignedReviewers = pr.AssignedReviewers.Select(r => new UserDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsActive = r.IsActive
                }).ToList()
            };
        }
        public async Task DeleteAsync(Guid id)
        {
            var pr = await _prRepository.GetByIdAsync(id);
            if (pr == null)
                throw new PullRequestNotFoundException(id);
            await _prRepository.DeleteAsync(pr);
        }
        public async Task AssignReviewersAsync(Guid prId, List<Guid> reviewerIds)
        {
            var pr = await _prRepository.GetByIdAsync(prId);
            if (pr == null)
                throw new PullRequestNotFoundException(prId);
            foreach (var reviewerId in reviewerIds)
            {
                var reviewer = await _userRepository.GetByIdAsync(reviewerId);
                if (reviewer == null)
                    throw new UserNotFoundException(reviewerId);
                pr.AssignReviewer(reviewer);
            }
            await _prRepository.UpdateAsync(pr);
        }
        public async Task ChangeStatusAsync(Guid prId, string status)
        {
            var pr = await _prRepository.GetByIdAsync(prId);
            if (pr == null)
                throw new PullRequestNotFoundException(prId);
            if (Enum.TryParse<PrStatus>(status, true, out var newStatus))
            {
                if (newStatus == PrStatus.MERGED)
                    pr.Merge();
                else
                    throw new InvalidPullRequestOperationException("Можно менять статус только на MERGED через сервис.");
            }
            else
            {
                throw new InvalidPullRequestOperationException("Некорректный статус PR.");
            }

            await _prRepository.UpdateAsync(pr);
        }
    }
}
