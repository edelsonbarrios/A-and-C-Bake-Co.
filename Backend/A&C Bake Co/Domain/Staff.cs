using Domain.Common;
using Domain.Enums;

namespace Domain
{
    public class Staff : ArchivableEntity
    {
        public long Id { get; set; }
        public string Username { get; private set; } = null!;
        public string HashedPassword { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public string FirstName { get; private set; } = null!;
        public UserRole Role { get; private set; } = UserRole.Administrator;
        public uint Version { get; private set; } 
        private Staff() { } // for EF Core. Reason: EF Core first creates an empty object before it populate the object's properties.

        public Staff(string userName, string hashedPassword, string lastName, string firstName, UserRole role)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userName);
            ArgumentException.ThrowIfNullOrWhiteSpace(hashedPassword);
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);

            Username = userName;
            HashedPassword = hashedPassword;
            LastName = lastName;
            FirstName = firstName;
            Role = role;
        }

        public void Update(string userName, string lastName, string firstName, UserRole newRole)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userName);
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);

            Username = userName;
            LastName = lastName;
            FirstName = firstName;
            Role = newRole;
        }

        public void ChangePassword(string newHashedPassword)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newHashedPassword);

            HashedPassword = newHashedPassword;
        }
    }
}
