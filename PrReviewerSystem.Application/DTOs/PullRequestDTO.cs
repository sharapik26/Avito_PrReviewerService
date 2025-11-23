using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrReviewerSystem.Domain.Enums;

namespace PrReviewerSystem.Application.DTOs
{
    public class PullRequestDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }

        public TeamDTO ReviewTeam { get; set; }
        public Status.PrStatus Status {get; set; }
        public UserDTO Author { get; set; }
        public List<UserDTO> AssignedReviewers { get; set; } = new();

    }
}
