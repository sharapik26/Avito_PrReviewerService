using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class TeamNotFoundException : DomainException
    {
        public TeamNotFoundException(Guid id)
            : base($"Команда с ID {id} не найдена.") { }
    }
}

