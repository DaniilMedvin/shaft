namespace Shaft.Core.Exceptions;

public class OverloadException : Exception
{
    public OverloadException(string? message)
        : base(message) { }
}
