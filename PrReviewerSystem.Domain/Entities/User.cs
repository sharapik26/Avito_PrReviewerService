using PrReviewerSystem.Domain.Exceptions;
using System;

namespace PrReviewerSystem.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public bool IsActive { get; private set; }

        protected User() { }

        public User(string name, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidEntityStateException("Имя пользователя не может быть пустым.");

            Id = Guid.NewGuid();
            Name = name;
            IsActive = isActive;
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new InvalidEntityStateException("Имя пользователя не может быть пустым.");
            Name = newName;
        }
    }
}
