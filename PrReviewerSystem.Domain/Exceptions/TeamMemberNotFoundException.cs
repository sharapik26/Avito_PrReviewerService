using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class TeamMemberNotFoundException : DomainException
    {
        public TeamMemberNotFoundException(Guid userId)
            : base($"Пользователь {userId} не найден в команде.") { }
    }
}
