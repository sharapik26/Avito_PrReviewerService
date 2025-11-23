using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class PullRequestAlreadyExistsException : DomainException
    {
        public PullRequestAlreadyExistsException(Guid id)
            : base($"Pull Request с ID {id} уже существует.") { }
    }
}
