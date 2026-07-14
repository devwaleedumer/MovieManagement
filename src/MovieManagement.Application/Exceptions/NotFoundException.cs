using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace MovieManagement.Application.Exceptions;

public class NotFoundException : CustomException
{
    public NotFoundException()
        : base("Resource not found.", Array.Empty<string>(), HttpStatusCode.NotFound)
    {
    }

    public NotFoundException(string message)
        : base(message, Array.Empty<string>(), HttpStatusCode.NotFound)
    {
    }

    public NotFoundException(string message, IEnumerable<string> errors)
        : base(message, errors.ToList(), HttpStatusCode.NotFound)
    {
    }

    public NotFoundException(string message, Exception innerException)
        : base(message, innerException, HttpStatusCode.NotFound)
    {
    }
}