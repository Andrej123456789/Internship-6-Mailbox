using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal sealed class UserRepository(MailboxDbContext dbContext) : BaseRepository<User>(dbContext), IUserRepository
    {
        public User? GetByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<User> GetByEmails(IEnumerable<string> emails)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<User> GetAllSortedByEmail()
        {
            throw new NotImplementedException();
        }

        public bool EmailExists(string email)
        {
            throw new NotImplementedException();
        }
    }
}
