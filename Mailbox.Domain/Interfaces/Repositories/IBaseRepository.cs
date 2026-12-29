using System;
using System.Collections.Generic;
using System.Text;

using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IBaseRepository<T> where T : BaseEntity
    {
        T? GetById(int id);
        IEnumerable<T> GetAll();
        ResponseResultType Add(T entity);
        ResponseResultType Update(T entity);
        ResponseResultType Delete(T entity);
        ResponseResultType SaveChanges();
    }
}
