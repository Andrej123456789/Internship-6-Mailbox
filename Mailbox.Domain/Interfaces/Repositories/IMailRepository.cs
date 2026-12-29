using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IMailRepository : IBaseRepository<Mail>
    {
        Mail? GetByIdWithDetails(int id);
    }
}
