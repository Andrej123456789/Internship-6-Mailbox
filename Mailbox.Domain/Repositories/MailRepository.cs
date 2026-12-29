using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal sealed class MailRepository(MailboxDbContext dbContext) : BaseRepository<Mail>(dbContext), IMailRepository
    {
        public Mail? GetByIdWithDetails(int id)
        {
            throw new NotImplementedException();
        }
    }
}
