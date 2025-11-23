using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class InvalidPullRequestOperationException : DomainException
    {
        public InvalidPullRequestOperationException(string message)
            : base(message)
        {
        }
    }
}
