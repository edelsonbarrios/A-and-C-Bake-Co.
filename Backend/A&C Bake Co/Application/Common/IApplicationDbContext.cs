using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public interface IApplicationDbContext
    {
        public DbSet<Staff> Staffs { get; }
        public DbSet<Customer> Customers { get; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
