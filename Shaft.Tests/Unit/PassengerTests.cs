using Shaft.Core;
using Shaft.Core.Exceptions;

namespace Shaft.Tests.Unit;

public class PassengerTests
{
    private const int FloorsCount = 10;

    private static void RunUntilIdle(Building building)
    {
        for (int i = 0; i < 200 && !building.IsIdle; i++)
        {
            building.Step();
        }
        Assert.True(building.IsIdle);
    }

    [Fact]
    public void Board_OverCapacity_ThrowsOverload()
    {
        var elevator = new Elevator(1, capacity: 100);
        elevator.Board(new Passenger(1, 5, 80));

        Assert.Throws<OverloadException>(() => elevator.Board(new Passenger(1, 6, 30)));
        Assert.Equal(80, elevator.Load);
    }

    [Fact]
    public void Board_WithinCapacity_AddsPassengerAndStop()
    {
        var elevator = new Elevator(1);

        elevator.Board(new Passenger(1, 5, 80));

        Assert.Single(elevator.Passengers);
        Assert.Contains(5, elevator.RequestedFloors);
    }

    [Fact]
    public void AddPassenger_RidesToDestination_LeavesElevatorThere()
    {
        var elevator = new Elevator(1);
        var building = new Building(FloorsCount, elevator);
        int exitFloor = 0;
        elevator.DoorsOpened += (_, e) =>
        {
            if (elevator.Passengers.Count == 0 && building.WaitingPassengers.Count == 0)
            {
                exitFloor = e.Floor;
            }
        };

        building.AddPassenger(new Passenger(3, 8, 80));
        RunUntilIdle(building);

        Assert.Equal(8, exitFloor);
        Assert.Equal(8, elevator.CurrentFloor);
        Assert.Empty(elevator.Passengers);
    }

    [Fact]
    public void AddPassenger_ElevatorFull_WaitsAndTakesNextElevator()
    {
        var first = new Elevator(1, capacity: 100);
        var second = new Elevator(2, capacity: 100);
        second.MoveTo(9);
        var building = new Building(FloorsCount, first, second);

        building.AddPassenger(new Passenger(1, 5, 80));
        building.AddPassenger(new Passenger(1, 6, 80));
        building.Step();

        Assert.Single(first.Passengers);
        Assert.Single(building.WaitingPassengers);

        RunUntilIdle(building);
        Assert.Empty(building.WaitingPassengers);
        Assert.Equal(6, second.CurrentFloor);
    }

    [Fact]
    public void AddPassenger_HeavierThanAnyElevator_ThrowsOverload()
    {
        var building = new Building(FloorsCount, new Elevator(1, capacity: 100));

        Assert.Throws<OverloadException>(() => building.AddPassenger(new Passenger(1, 5, 120)));
    }

    [Fact]
    public void AddPassenger_SameFromAndTo_ThrowsInvalidFloor()
    {
        var building = new Building(FloorsCount, new Elevator(1));

        Assert.Throws<InvalidFloorException>(() => building.AddPassenger(new Passenger(4, 4, 70)));
    }

    [Fact]
    public void Step_PassengersOnSameFloorOppositeWays_CallsOneElevator()
    {
        var first = new Elevator(1);
        var second = new Elevator(2);
        second.MoveTo(9);
        var building = new Building(FloorsCount, first, second);

        building.AddPassenger(new Passenger(5, 8, 70));
        building.AddPassenger(new Passenger(5, 2, 70));
        building.Step();

        Assert.Contains(5, first.RequestedFloors);
        Assert.True(second.IsFree);
    }
}
