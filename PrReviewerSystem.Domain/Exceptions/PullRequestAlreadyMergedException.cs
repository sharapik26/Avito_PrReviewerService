using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class PullRequestAlreadyMergedException : DomainException
    {
        public PullRequestAlreadyMergedException()
            : base("Pull Request уже находится в состоянии MERGED.") { }
    }
}

