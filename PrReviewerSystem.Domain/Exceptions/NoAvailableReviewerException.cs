using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class NoAvailableReviewerException : DomainException
    {
        public NoAvailableReviewerException()
            : base("Нет доступных активных ревьюверов для назначения.") { }
    }
}

