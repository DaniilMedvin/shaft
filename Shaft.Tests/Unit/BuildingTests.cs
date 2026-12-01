using Shaft.Core;

namespace Shaft.Tests.Unit;

public class BuildingTests
{
    public const int FloorsCount = 10;
    [Fact]
    public void Step_Called_StepsElevator()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);

        elevator.RequestFloor(5);
        building.Step();

        Assert.Equal(ElevatorState.MovingUp, elevator.State);
    }
}
