using Shaft.Core;
using Shaft.Core.Exceptions;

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

    [Fact]
    public void Step_PendingCall_PassesFloorToElevator()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);

        building.AddCall(new Call(5, Direction.Up));
        building.Step();

        Assert.Equal(ElevatorState.MovingUp, elevator.State);
    }

    [Fact]
    public void AddCall_FloorZero_ThrowsInvalidFloor()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);

        Assert.Throws<InvalidFloorException>(() => building.AddCall(new Call(0, Direction.Down)));
    }

    [Fact]
    public void AddCall_FloorAboveBuilding_ThrowsInvalidFloor()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);

        Assert.Throws<InvalidFloorException>(() => building.AddCall(new Call(FloorsCount + 1, Direction.Up)));
    }
    
    [Theory]
    [MemberData(nameof(Calls))]
    public void AddCall_FirstAndLastFloor_DoesNotThrow(Call call)
    {
        var elevator = new Elevator(1);
        elevator.MoveTo(5);
        var building = new Building(FloorsCount, elevator);
        
        building.AddCall(call);
        building.Step();
        
        Assert.Equal(call.Floor, elevator.RequestedFloors.Single());
    }
    public static IEnumerable<object[]> Calls()
    {
        yield return new object[] { new Call(1, Direction.Down) };
        yield return new object[] { new Call(FloorsCount, Direction.Up) };
    }
}
