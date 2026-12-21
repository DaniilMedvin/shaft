namespace Shaft.Core;

public record Passenger(int From, int To, int Weight)
{
    public Direction Dir => To > From ? Direction.Up : Direction.Down;
}
