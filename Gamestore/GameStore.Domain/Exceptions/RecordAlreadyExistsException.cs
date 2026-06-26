using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Domain.Exceptions;

public class RecordAlreadyExistsException : Exception
{
    public RecordAlreadyExistsException() : base("Record already exists.")
    {
    }

    public RecordAlreadyExistsException(string message) : base(message)
    {
    }

    public RecordAlreadyExistsException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
