using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class TeamMustHaveMembersException : DomainException
    {
        public TeamMustHaveMembersException()
            : base("Команда должна содержать хотя бы одного участника.") { }
    }
}

