using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal abstract class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly MailboxDbContext DbContext;
        private readonly DbSet<T> _dbSet;

        protected BaseRepository(MailboxDbContext dbContext)
        {
            DbContext = dbContext;
            _dbSet = DbContext.Set<T>();
        }

        public T? GetById(int id) => _dbSet.Find(id);

        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public ResponseResultType Add(T entity)
        {
            _dbSet.Add(entity);
            return SaveChanges();
        }

        public ResponseResultType Update(T entity)
        {
            _dbSet.Update(entity);
            return SaveChanges();
        }

        public ResponseResultType Delete(T entity)
        {
            _dbSet.Remove(entity);
            return SaveChanges();
        }

        public ResponseResultType SaveChanges()
        {
            try
            {
                UpdateTimestamps();

                return DbContext.SaveChanges() > 0
                    ? ResponseResultType.Success
                    : ResponseResultType.NoChanges;
            }
            catch (DbUpdateException ex)
            {
                Console.Error.WriteLine($"Database error: {ex.InnerException?.Message ?? ex.Message}");
                return ResponseResultType.DatabaseError;
            }
        }

        private void UpdateTimestamps()
        {
            var modifiedEntries = DbContext.ChangeTracker
                .Entries<BaseEntity>()
                .Where(entry => entry.State == EntityState.Modified);

            foreach (var entry in modifiedEntries)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}
