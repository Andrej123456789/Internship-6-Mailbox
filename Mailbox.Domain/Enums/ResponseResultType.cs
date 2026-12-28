using System;
using System.Collections.Generic;
using System.Text;

namespace Mailbox.Domain.Enums
{
    public enum ResponseResultType
    {
        Success,
        NotFound,
        AlreadyExists,
        NoChanges,
        ValidationError,
        Unauthorized,
        DatabaseError
    }
}
