using PrReviewerSystem.Domain.Exceptions;
using PrReviewerSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Entities
{
    public class PullRequest
    {
        public Guid Id { get; private set; }

        public string Title { get; private set; }

        public User Author { get; private set; }

        public Team ReviewTeam { get; private set; }

        public Enums.Status.PrStatus Status { get; private set; }

        private readonly List<User> _assignedReviewers = new();
        public IReadOnlyList<User> AssignedReviewers => _assignedReviewers;

        protected PullRequest() { }
        public PullRequest(string title, User author, Team reviewTeam, List<User> assignedReviewers)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new InvalidEntityStateException("Заголовок запроса на слияние не может быть пустым.");

            if (author == null)
                throw new EntityNullException(nameof(author));

            if (reviewTeam == null)
                throw new EntityNullException(nameof(reviewTeam));

            Id = Guid.NewGuid();
            Title = title;
            Status = Enums.Status.PrStatus.OPEN;

            if (assignedReviewers != null)
                _assignedReviewers.AddRange(assignedReviewers);
            else
            {
                var candidates = reviewTeam.Members
                    .Where(m => m.IsActive && m.Id != author.Id)
                    .ToList();

                var random = new Random();
                while (_assignedReviewers.Count < 2 && candidates.Count > 0)
                {
                    int index = random.Next(candidates.Count);
                    _assignedReviewers.Add(candidates[index]);
                    candidates.RemoveAt(index);
                }
            }

        }

        public void Merge()
        {
            if (Status == Enums.Status.PrStatus.MERGED)
                throw new PullRequestAlreadyMergedException();

            Status = Enums.Status.PrStatus.MERGED;
        }

        public void AssignReviewer(User reviewer)
        {
            if (reviewer == null)
                throw new EntityNullException(nameof(reviewer));

            if (!ReviewTeam.Members.Any(m => m.Id == reviewer.Id))
                throw new InvalidPullRequestOperationException("Ревьювер должен быть участником команды для обзора.");

            if (AssignedReviewers.Any(r => r.Id == reviewer.Id))
                throw new DuplicateReviewerException(reviewer.Name);
            if (AssignedReviewers.Count >= 2)
                throw new MaxReviewersExceededException();
            if (!reviewer.IsActive)
                throw new InvalidPullRequestOperationException("Ревьювер должен быть активным.");

            _assignedReviewers.Add(reviewer);
        }

        public User ReassignReviewer(User oldReviewer)
        {
            if (Status == Enums.Status.PrStatus.MERGED)
                throw new InvalidPullRequestOperationException("После MERGED менять список ревьюверов нельзя.");
            if (!AssignedReviewers.Any(r => r.Id == oldReviewer.Id))
                throw new ReviewerNotAssignedException(oldReviewer.Id);
            var candidates = ReviewTeam.Members
                .Where(m => m.IsActive && m.Id != Author.Id && !AssignedReviewers.Any(r => r.Id == m.Id))
                .ToList();
            if (candidates.Count == 0)
                throw new NoAvailableReviewerException();
            var random = new Random();
            var replacement = candidates[random.Next(candidates.Count)];

            int index = _assignedReviewers.FindIndex(r => r.Id == oldReviewer.Id);
            _assignedReviewers[index] = replacement;
            return replacement;
        }
        public void Rename(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new InvalidEntityStateException("Заголовок запроса на слияние не может быть пустым.");

            Title = title;
        }

    }
}
