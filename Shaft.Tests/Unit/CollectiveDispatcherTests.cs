using Shaft.Core;

namespace Shaft.Tests.Unit;

public class CollectiveDispatcherTests
{
    private readonly CollectiveDispatcher _dispatcher = new();

    private static Elevator MovingUpFromFirstFloor(int number, int target)
    {
        var elevator = new Elevator(number);
        elevator.RequestFloor(target);
        elevator.Step();
        elevator.Step();
        return elevator;
    }

    [Fact]
    public void Choose_MovingTowardCall_BeatsCloserFreeElevator()
    {
        var passing = MovingUpFromFirstFloor(1, 9);
        var free = new Elevator(2);
        free.MoveTo(6);

        var chosen = _dispatcher.Choose(new Call(5, Direction.Up), [passing, free]);

        Assert.Same(passing, chosen);
    }

    [Fact]
    public void Choose_AlreadyPassedCallFloor_IsNotChosen()
    {
        var passed = MovingUpFromFirstFloor(1, 9);
        var free = new Elevator(2);
        free.MoveTo(8);

        var chosen = _dispatcher.Choose(new Call(1, Direction.Up), [passed, free]);

        Assert.Same(free, chosen);
    }

    [Fact]
    public void Choose_MovingOppositeToCallDirection_IsNotChosen()
    {
        var movingUp = MovingUpFromFirstFloor(1, 9);
        var free = new Elevator(2);
        free.MoveTo(8);

        var chosen = _dispatcher.Choose(new Call(5, Direction.Down), [movingUp, free]);

        Assert.Same(free, chosen);
    }

    [Fact]
    public void Choose_NoPassingAndAllBusy_ReturnsNull()
    {
        var movingUp = MovingUpFromFirstFloor(1, 9);

        var chosen = _dispatcher.Choose(new Call(1, Direction.Up), [movingUp]);

        Assert.Null(chosen);
    }
}
