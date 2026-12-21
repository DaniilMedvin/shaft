using Shaft.Core;

namespace Shaft.Tests.Unit;

public class NearestIdleDispatcherTests
{
    private readonly NearestIdleDispatcher _dispatcher = new();

    [Fact]
    public void Choose_SeveralFree_ReturnsNearest()
    {
        var far = new Elevator(1);
        var near = new Elevator(2);
        near.MoveTo(6);

        var chosen = _dispatcher.Choose(new Call(7, Direction.Down), [far, near]);

        Assert.Same(near, chosen);
    }

    [Fact]
    public void Choose_EqualDistance_ReturnsLowerNumber()
    {
        var first = new Elevator(1);
        first.MoveTo(3);
        var second = new Elevator(2);
        second.MoveTo(7);

        var chosen = _dispatcher.Choose(new Call(5, Direction.Up), [second, first]);

        Assert.Same(first, chosen);
    }

    [Fact]
    public void Choose_AllBusy_ReturnsNull()
    {
        var elevator = new Elevator(1);
        elevator.RequestFloor(5);
        elevator.Step();

        var chosen = _dispatcher.Choose(new Call(3, Direction.Up), [elevator]);

        Assert.Null(chosen);
    }

    [Fact]
    public void Choose_NearestIsBusy_ReturnsFreeOne()
    {
        var busy = new Elevator(1);
        busy.RequestFloor(5);
        busy.Step();
        var free = new Elevator(2);
        free.MoveTo(9);

        var chosen = _dispatcher.Choose(new Call(2, Direction.Up), [busy, free]);

        Assert.Same(free, chosen);
    }
}
