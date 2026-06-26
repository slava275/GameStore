using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Domain.Exceptions;

public class EntityInUseException : Exception
{
    public EntityInUseException() : base("Entity is in use and cannot be deleted.")
    {
    }
    public EntityInUseException(string message) : base(message)
    {
    }
    public EntityInUseException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
