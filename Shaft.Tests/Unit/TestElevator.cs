using Shaft.Core;

namespace Shaft.Tests.Unit;

internal static class TestElevator
{
    public static void MoveTo(this Elevator elevator, int target)
    {
        elevator.RequestFloor(target);
        do
        {
            elevator.Step();
        } while (elevator.State != ElevatorState.Idle);
    }

    public static void MoveToNextTarget(this Elevator elevator)
    {
        do
        {
            elevator.Step();
        } while (elevator.State != ElevatorState.Idle);
    }
}
