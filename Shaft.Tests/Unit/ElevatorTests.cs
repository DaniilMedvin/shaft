using Shaft.Core;

namespace Shaft.Tests.Unit;

public class ElevatorTests
{
    public const int FloorNum = 3;
    [Fact]
    public void RequestFloor_OtherFloorWhileIdle_KeepsStateIdle()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);

        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    public void RequestFloor_OtherFloorWhileMovingUp_KeepsMovingUp()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);

        elevator.Step();
        Assert.Equal(ElevatorState.MovingUp, elevator.State);

        elevator.RequestFloor(FloorNum - 1);
        Assert.Equal(ElevatorState.MovingUp, elevator.State);
    }

    [Fact]
    public void RequestFloor_OtherFloorWhileMovingDown_KeepsMovingDown()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);

        elevator.RequestFloor(FloorNum - 2);
        elevator.Step();
        elevator.RequestFloor(FloorNum + 5);
        Assert.Equal(ElevatorState.MovingDown, elevator.State);
    }

    [Fact]
    public void RequestFloor_OtherFloorWhileDoorsOpen_KeepsDoorsOpen()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        elevator.RequestFloor(FloorNum + 3);

        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void RequestFloor_DuplicateFloor_IsServedOnce()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        elevator.RequestFloor(FloorNum);
        elevator.RequestFloor(FloorNum + 1);
        elevator.RequestFloor(FloorNum + 1);

        Assert.Equal(1, elevator.RequestedFloors.Count(floor => floor == FloorNum));
        Assert.Equal(1, elevator.RequestedFloors.Count(floor => floor == FloorNum + 1));
    }

    [Fact]
    public void Step_NoStops_StaysIdle()
    {
        var elevator = new Elevator(1);

        elevator.Step();

        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    public void Step_StopAbove_StartsMovingUp()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        elevator.Step();

        Assert.Equal(ElevatorState.MovingUp, elevator.State);
    }

    [Fact]
    public void Step_StopBelow_StartsMovingDown()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);
        elevator.RequestFloor(FloorNum - 2);
        elevator.Step();

        Assert.Equal(ElevatorState.MovingDown, elevator.State);
    }

    [Fact]
    public void RequestFloor_CurrentFloorWhileIdle_OpensDoors()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);
        elevator.RequestFloor(FloorNum);
        elevator.Step();

        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void RequestFloor_CurrentFloorWhileMovingUp_KeepsMovingUp()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum + 10);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.MovingUp, elevator.State);
        elevator.RequestFloor(elevator.CurrentFloor);
        elevator.Step();

        Assert.Equal(ElevatorState.MovingUp, elevator.State);
    }

    [Fact]
    public void RequestFloor_CurrentFloorWhileMovingDown_KeepsMovingDown()
    {
        var elevator = new Elevator(1);

        int floorNum = FloorNum + 10;
        elevator.RequestFloor(floorNum);
        for (int i = 0; i < floorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < 3; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.MovingDown, elevator.State);

        elevator.RequestFloor(elevator.CurrentFloor);
        elevator.Step();

        Assert.Equal(ElevatorState.MovingDown, elevator.State);
    }

    [Fact]
    public void Step_MovingUpReachesTarget_OpensDoors()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }

        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void Step_MovingDownReachesTarget_OpensDoors()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);

        elevator.RequestFloor(FloorNum - 1);
        for (int i = 0; i < FloorNum - 1; i++)
        {
            elevator.Step();
        }

        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void RequestFloor_CurrentFloorWhileDoorsOpen_IsIgnored()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        elevator.RequestFloor(elevator.CurrentFloor);

        Assert.Empty(elevator.RequestedFloors);
    }

    [Fact]
    public void RequestFloor_CurrentFloorWhileDoorsOpen_DoesNotExtendOpenTime()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

        for (int i = 0; i < Elevator.DoorOpenDuration - 1; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

        elevator.RequestFloor(elevator.CurrentFloor);
        elevator.Step();

        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    public void Step_DoorsOpenForThreeTicks_BecomesIdle()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

        for (int i = 0; i < Elevator.DoorOpenDuration - 1; i++)
        {
            elevator.Step();
            Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        }
        elevator.Step();

        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    public void Step_DoorsOpenForTwoTicks_StaysOpen()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);

        for (int i = 0; i < Elevator.DoorOpenDuration - 2; i++)
        {
            elevator.Step();
            Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
        }
        elevator.Step();

        Assert.Equal(ElevatorState.DoorsOpen, elevator.State);
    }

    [Fact]
    public void Step_SecondStopServed_KeepsDoorsOpenForThreeTicks()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);

        elevator.RequestFloor(FloorNum + 3);
        for (int i = 0; i < FloorNum + 3 + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }
        Assert.Equal(ElevatorState.Idle, elevator.State);
    }

    [Fact]
    public void RequestFloor_FloorServedEarlier_CanBeRequestedAgain()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }

        elevator.RequestFloor(FloorNum + 5);
        for (int i = 0; i < FloorNum + Elevator.DoorOpenDuration; i++)
        {
            elevator.Step();
        }

        elevator.RequestFloor(FloorNum);

        Assert.Single(elevator.RequestedFloors);
    }

    [Fact]
    public void Step_SeveralStops_ServesInFloorOrder()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(5);
        elevator.RequestFloor(3);
        elevator.RequestFloor(7);

        MoveToNextTarget(elevator);
        Assert.Equal(3, elevator.CurrentFloor);

        MoveToNextTarget(elevator);
        Assert.Equal(5, elevator.CurrentFloor);

        MoveToNextTarget(elevator);
        Assert.Equal(7, elevator.CurrentFloor);
    }

    [Fact]
    public void Step_StopsAboveAndBelow_FinishesUpThenTurnsDown()
    {
        var elevator = new Elevator(1);
        MoveTo(elevator, 5);

        elevator.RequestFloor(7);
        elevator.RequestFloor(2);
        MoveToNextTarget(elevator);
        Assert.Equal(7, elevator.CurrentFloor);

        MoveToNextTarget(elevator);
        Assert.Equal(2, elevator.CurrentFloor);
    }

    [Fact]
    public void Step_MovingUpPassesNonTargetFloor_KeepsMovingUp()
    {
        var elevator = new Elevator(1);

        elevator.RequestFloor(FloorNum);
        for (int i = 0; i < FloorNum - 1; i++)
        {
            elevator.Step();
        }

        Assert.Equal(ElevatorState.MovingUp, elevator.State);
    }

    [Fact]
    public void Step_MovingDownPassesNonTargetFloor_KeepsMovingDown()
    {
        var elevator = new Elevator(1);

        MoveTo(elevator);

        elevator.RequestFloor(1);
        for (int i = 0; i < FloorNum - 1; i++)
        {
            elevator.Step();
        }
        Assert.Equal(2, elevator.CurrentFloor);
        Assert.Equal(ElevatorState.MovingDown, elevator.State);
    }

    private void MoveTo(Elevator elevator, int target = FloorNum)
    {
        elevator.RequestFloor(target);
        do
        {
            elevator.Step();
        } while (elevator.State != ElevatorState.Idle);
    }

    private void MoveToNextTarget(Elevator elevator)
    {
        do
        {
            elevator.Step();
        } while (elevator.State != ElevatorState.Idle);
    }

    [Fact]
    public void Step_ReachesRequestedFloor_RaisesArrivedWithFloor()
    {
        var elevator = new Elevator(2);
        ElevatorEventArgs? received = null;
        elevator.Arrived += (_, e) => received = e;
        elevator.RequestFloor(FloorNum);

        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }

        Assert.NotNull(received);
        Assert.Equal(FloorNum, received.Floor);
        Assert.Equal(2, received.ElevatorNumber);
    }

    [Fact]
    public void Step_ReachesRequestedFloor_RaisesDoorsOpened()
    {
        var elevator = new Elevator(2);
        ElevatorEventArgs? received = null;
        elevator.DoorsOpened += (_, e) => received = e;
        elevator.RequestFloor(FloorNum);

        for (int i = 0; i < FloorNum; i++)
        {
            elevator.Step();
        }

        Assert.NotNull(received);
        Assert.Equal(FloorNum, received.Floor);
        Assert.Equal(2, received.ElevatorNumber);
    }

    [Fact]
    public void Step_PassesNotRequestedFloor_DoesNotRaiseArrived()
    {
        var elevator = new Elevator(1);
        var arrivedFloors = new List<int>();
        elevator.Arrived += (_, e) => arrivedFloors.Add(e.Floor);
        elevator.RequestFloor(FloorNum);

        elevator.Step();
        elevator.Step();

        Assert.Equal(2, elevator.CurrentFloor);
        Assert.Empty(arrivedFloors);
    }

    [Fact]
    public void RequestFloor_CurrentFloorWhenIdle_RaisesDoorsOpenedButNotArrived()
    {
        var elevator = new Elevator(1);
        bool arrived = false;
        bool doorsOpened = false;
        elevator.Arrived += (_, _) => arrived = true;
        elevator.DoorsOpened += (_, _) => doorsOpened = true;

        elevator.RequestFloor(elevator.CurrentFloor);

        Assert.True(doorsOpened);
        Assert.False(arrived);
    }
}
