namespace Shaft.Core.Exceptions;

public class InvalidElevatorException : Exception
{
    public InvalidElevatorException(string? message)
        : base(message) { }
}
