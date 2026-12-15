namespace Shaft.Core.Exceptions;

public class ScenarioParseException : Exception
{
    public int Line { get; }

    public ScenarioParseException(string message, int line) : base(message)
    {
        Line = line;
    }
}
