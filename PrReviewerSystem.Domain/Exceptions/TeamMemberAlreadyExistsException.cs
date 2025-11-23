using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class TeamMemberAlreadyExistsException : DomainException
    {
        public TeamMemberAlreadyExistsException(Guid userId)
            : base($"Пользователь {userId} уже состоит в команде.") { }
    }
}

