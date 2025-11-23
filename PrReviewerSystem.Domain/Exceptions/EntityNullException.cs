using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class EntityNullException : DomainException
    {
        public EntityNullException(string entityName)
            : base($"{entityName} не может быть null.")
        {
        }
    }
}
