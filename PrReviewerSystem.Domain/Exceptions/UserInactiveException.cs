using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Exceptions
{
    public class UserInactiveException : DomainException
    {
        public UserInactiveException(Guid id)
            : base($"Пользователь {id} неактивен и не может быть назначен.") { }
    }
}
