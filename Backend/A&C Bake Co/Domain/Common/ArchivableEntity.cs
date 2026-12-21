using System;
using System.Collections.Generic;
using System.Text;
using Domain.Common;

namespace Domain
{
    public abstract class ArchivableEntity : AuditableEntity
    {
        public bool IsActive { get; set; } = true;
        public DateTimeOffset? ArchivedAt { get; set; }
        public string? ArchivedBy { get; set; }
        public DateTimeOffset? RestoredAt { get; set;  }
        public string? RestoredBy { get; set; }

        public void Archive(string by, DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(by);

            if (!IsActive) return;
            IsActive = false;
            ArchivedAt = now;
            ArchivedBy = by;
        }

        public void Restore(string by, DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(by);

            if (IsActive) return;
            IsActive = true;
            RestoredAt = now;
            RestoredBy = by;
        }
    }
}
