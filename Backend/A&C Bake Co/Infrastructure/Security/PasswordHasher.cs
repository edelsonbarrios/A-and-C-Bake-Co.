namespace Infrastructure.Security
{
    internal sealed class PasswordHasher : IPasswordHasher
    {
        private const int workFactor = 12;

        public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor);

        public bool Verify(string passwordHash, string password) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
