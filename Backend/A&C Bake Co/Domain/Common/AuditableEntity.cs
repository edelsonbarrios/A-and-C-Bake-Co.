namespace Domain.Common
{
    public abstract class AuditableEntity
    {
        public DateTimeOffset? LasLoginAt { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public string CreatedBy { get; private set; } = null!;
        public DateTimeOffset? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
