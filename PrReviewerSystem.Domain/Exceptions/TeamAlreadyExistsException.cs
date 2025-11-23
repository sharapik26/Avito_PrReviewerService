using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class TeamAlreadyExistsException : DomainException
    {
        public TeamAlreadyExistsException(string name)
            : base($"Команда с именем '{name}' уже существует.") { }
    }
}

