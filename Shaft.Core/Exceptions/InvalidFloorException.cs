namespace Shaft.Core.Exceptions;

public class InvalidFloorException : Exception
{
    public InvalidFloorException(string? message) 
        : base(message) { }
}