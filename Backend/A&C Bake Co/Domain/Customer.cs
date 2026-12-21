using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Customer : ArchivableEntity
    {
        public long Id { get; set; }
        public string LastName { get; private set; } = null!;
        public string FirstName { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public string? Email { get; private set; }

        private Customer() { } // for EF Core.

        public Customer(string lastName, string firstName, string phoneNumber, string? email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            LastName = lastName.Trim();
            FirstName = firstName.Trim();
            PhoneNumber = phoneNumber.Trim();
            Email = email.Trim().ToLowerInvariant();
        }

        public void Update(string lastName, string firstName, string phoneNumber, string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
            ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            LastName = lastName;
            FirstName = firstName;
            PhoneNumber = phoneNumber;
            Email = email;
        }
    }
}
