using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class ReviewerNotAssignedException : DomainException
    {
        public ReviewerNotAssignedException(Guid reviewerId)
            : base($"Ревьювер {reviewerId} не назначен на этот PR.") { }
    }
}

