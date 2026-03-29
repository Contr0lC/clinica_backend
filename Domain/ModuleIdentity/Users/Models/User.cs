using Domain.Shared.ValueObjects;
using Domain.ModuleIdentity.Roles.Models;

namespace Domain.ModuleIdentity.Users.Models
{
    public class User
    {
        private readonly List<Role> _roles = new();

        public Guid Id { get; private set; }
        public Identification Identification { get; private set; }
        public Name FirstName { get; private set; }
        public Name? LastName { get; private set; }
        public Email Email { get; private set; }
        public Phone? Phone { get; private set; }
        public Password? Password { get; private set; }

        public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();

        private User(
            Guid id,
            Identification identification,
            Name firstName,
            Name? lastName,
            Email email,
            Phone? phone,
            Password? password = null)
        {
            Id = id;
            Identification = identification;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Password = password;
        }

        public static User Create(
            Guid? id,
            string identification,
            string firstName,
            string? lastName,
            string email,
            string? phone,
            string? password = null)
        {
            return new User(
                id ?? Guid.NewGuid(),
                Identification.Create(identification),
                Name.Create(firstName, "nombres"),
                string.IsNullOrWhiteSpace(lastName)
                    ? null
                    : Name.Create(lastName, "apellidos"),
                Email.Create(email),
                string.IsNullOrWhiteSpace(phone)
                    ? null
                    : Phone.Create(phone),
                string.IsNullOrWhiteSpace(password)
                    ? null
                    : Password.Create(password)
            );
        }

        public void Update(
            string? identification = null,
            string? firstName = null,
            string? lastName = null,
            string? email = null,
            string? phone = null,
            string? password = null)
        {
            if (identification is not null)
                Identification = Identification.Create(identification);

            if (firstName is not null)
                FirstName = Name.Create(firstName, "nombres");

            if (lastName is not null)
                LastName = Name.Create(lastName, "apellidos");

            if (email is not null)
                Email = Email.Create(email);

            if (phone is not null)
                Phone = Phone.Create(phone);

            if (password is not null)
                Password = Password.Create(password);
        }

        public void AssignRole(Role role)
        {
            if (_roles.Any(r => r.Id == role.Id))
                return;

            _roles.Add(role);
        }

        public void AssignRole(Guid roleId)
        {
            AssignRole(Role.FromId(roleId));
        }

        public void RemoveRole(Guid roleId)
        {
            var role = _roles.FirstOrDefault(r => r.Id == roleId);
            if (role is null) return;

            _roles.Remove(role);
        }

        public void ClearRoles()
        {
            _roles.Clear();
        }
    }
}
