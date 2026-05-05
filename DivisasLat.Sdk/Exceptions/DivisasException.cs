using System;

namespace DivisasLat.Sdk.Exceptions;

public class DivisasException : Exception
{
    public int StatusCode { get; }
    
    public DivisasException(string message) : base(message)
    {
    }

    public DivisasException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public DivisasException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
