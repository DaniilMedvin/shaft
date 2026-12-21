using Shaft.Core;

namespace Shaft.Tests.Unit;

public class EmergencyTests
{
    private const int FloorsCount = 10;

    [Fact]
    public void StartEmergency_MovingUp_GoesDownToFirstWithoutStops()
    {
        var elevator = new Elevator(1);
        elevator.MoveTo(5);
        elevator.RequestFloor(8);
        elevator.RequestFloor(3);
        elevator.Step();

        elevator.StartEmergency();
        Assert.Equal(ElevatorState.Emergency, elevator.State);
        Assert.Empty(elevator.RequestedFloors);

        for (int i = 0; i < 3; i++)
        {
            elevator.Step();
            Assert.Equal(ElevatorState.Emergency, elevator.State);
        }
        elevator.Step();

        Assert.Equal(1, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void StartEmergency_ReachesFirstFloor_AllPassengersLeave()
    {
        var elevator = new Elevator(1);
        elevator.MoveTo(3);
        elevator.Board(new Passenger(3, 9, 80));

        elevator.StartEmergency();
        elevator.Step();
        elevator.Step();

        Assert.Equal(1, elevator.CurrentFloor);
        Assert.Empty(elevator.Passengers);
    }

    [Fact]
    public void StartEmergency_AtFirstFloor_OpensDoorsOnNextStep()
    {
        var elevator = new Elevator(1);

        elevator.StartEmergency();
        elevator.Step();

        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void RequestFloor_DuringEmergency_IsIgnored()
    {
        var elevator = new Elevator(1);
        elevator.StartEmergency();

        elevator.RequestFloor(5);

        Assert.Empty(elevator.RequestedFloors);
    }

    [Fact]
    public void StartEmergency_DoorsOpenThreeTicks_ThenIdleOnFirstFloor()
    {
        var elevator = new Elevator(1);
        elevator.MoveTo(2);
        elevator.StartEmergency();
        elevator.Step();

        for (int i = 0; i < Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }

        Assert.Equal(ElevatorState.Idle, elevator.State);
        Assert.Equal(1, elevator.CurrentFloor);
    }

    [Fact]
    public void AddCall_DuringEmergency_IsNotAccepted()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);
        building.AddCall(new Call(7, Direction.Down));
        building.AddPassenger(new Passenger(4, 9, 70));

        building.StartEmergency();
        building.AddCall(new Call(5, Direction.Up));
        building.RequestFloor(1, 6);
        building.AddPassenger(new Passenger(2, 8, 70));
        for (int i = 0; i < 10 && !building.IsIdle; i++)
        {
            building.Step();
        }

        Assert.True(building.IsIdle);
        Assert.Equal(1, elevator.CurrentFloor);
        Assert.Empty(building.WaitingPassengers);
    }
}
