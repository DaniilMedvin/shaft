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

    [Fact]
    public void Step_TwoElevators_MovesBoth()
    {
        var first = new Elevator(1);
        var second = new Elevator(2);
        var building = new Building(FloorsCount, first, second);

        building.RequestFloor(1, 5);
        building.RequestFloor(2, 7);
        building.Step();

        Assert.Equal(ElevatorState.MovingUp, first.State);
        Assert.Equal(ElevatorState.MovingUp, second.State);
    }

    [Fact]
    public void RequestFloor_SecondElevator_GoesOnlyToSecond()
    {
        var first = new Elevator(1);
        var second = new Elevator(2);
        var building = new Building(FloorsCount, first, second);

        building.RequestFloor(2, 5);

        Assert.Empty(first.RequestedFloors);
        Assert.Equal(5, second.RequestedFloors.Single());
    }

    [Fact]
    public void RequestFloor_UnknownElevator_ThrowsInvalidElevator()
    {
        var building = new Building(FloorsCount, new Elevator(1), new Elevator(2));

        Assert.Throws<InvalidElevatorException>(() => building.RequestFloor(3, 5));
    }

    [Fact]
    public void RequestFloor_FloorAboveBuilding_ThrowsInvalidFloor()
    {
        var building = new Building(FloorsCount, new Elevator(1));

        Assert.Throws<InvalidFloorException>(() => building.RequestFloor(1, FloorsCount + 1));
    }

    [Fact]
    public void IsIdle_PendingCall_ReturnsFalse()
    {
        var building = new Building(FloorsCount, new Elevator(1));

        building.AddCall(new Call(5, Direction.Up));

        Assert.False(building.IsIdle);
    }

    [Fact]
    public void IsIdle_AllElevatorsDone_ReturnsTrue()
    {
        var building = new Building(FloorsCount, new Elevator(1), new Elevator(2));

        building.RequestFloor(2, 2);
        for (int i = 0; i < 10 && !building.IsIdle; i++)
        {
            building.Step();
        }

        Assert.True(building.IsIdle);
        Assert.Equal(2, building.Elevators[1].CurrentFloor);
    }

    [Fact]
    public void Step_AllElevatorsBusy_CallWaitsUntilElevatorIsFree()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);
        building.RequestFloor(1, 3);
        building.Step();

        building.AddCall(new Call(7, Direction.Down));
        building.Step();
        Assert.DoesNotContain(7, elevator.RequestedFloors);

        for (int i = 0; i < 20 && !elevator.RequestedFloors.Contains(7); i++)
        {
            building.Step();
        }
        Assert.Contains(7, elevator.RequestedFloors);
    }

    [Fact]
    public void Step_TwoCallsTwoFreeElevators_EachGetsOneCall()
    {
        var first = new Elevator(1);
        var second = new Elevator(2);
        var building = new Building(FloorsCount, first, second);

        building.AddCall(new Call(4, Direction.Up));
        building.AddCall(new Call(6, Direction.Up));
        building.Step();

        Assert.Equal(4, first.RequestedFloors.Single());
        Assert.Equal(6, second.RequestedFloors.Single());
    }
}
