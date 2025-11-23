using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class DuplicateReviewerException : DomainException
    {
        public DuplicateReviewerException(string reviewerName)
            : base($"Ревьювер '{reviewerName}' уже назначен на этот Pull Request.")
        {
        }
    }
}
