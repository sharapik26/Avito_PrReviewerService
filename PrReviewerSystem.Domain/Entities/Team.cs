using PrReviewerSystem.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrReviewerSystem.Domain.Entities
{
    public class Team
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        private readonly List<User> _members = new();
        public IReadOnlyList<User> Members => _members;

        protected Team() { }

        public Team(string name, List<User> members)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя команды не может быть пустым.", nameof(name));

            Name = name;
            if (members != null)
                _members.AddRange(members);

            Id = Guid.NewGuid();
        }

        public void AddMember(User user)
        {
            if (user == null)
                throw new InvalidEntityStateException("Пользователь не может быть null.");
            if (Members.Contains(user))
                throw new TeamMemberAlreadyExistsException(user.Id);


            _members.Add(user);
        }
        public void RemoveMember(User user)
        {
            var userToRemove = Members.FirstOrDefault(m => m.Id == user.Id);

            if (userToRemove == null)
                throw new TeamMemberNotFoundException(user.Id);


            _members.Remove(userToRemove);
        }
        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new InvalidEntityStateException("Имя команды не может быть пустым.");
            Name = newName;
        }
    }
}
