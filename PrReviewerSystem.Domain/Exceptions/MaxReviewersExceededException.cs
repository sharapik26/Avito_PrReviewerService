using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class MaxReviewersExceededException : DomainException
    {
        public MaxReviewersExceededException()
            : base("Нельзя назначать больше двух ревьюверов.") { }
    }
}

