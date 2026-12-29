using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IUserRepository : IBaseRepository<User>
    {
        User? GetByEmail(string email);
        IEnumerable<User> GetByEmails(IEnumerable<string> emails);
        IEnumerable<User> GetAllSortedByEmail();
        bool EmailExists(string email);
    }
}
