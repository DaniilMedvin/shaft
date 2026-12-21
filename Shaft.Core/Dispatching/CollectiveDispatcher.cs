namespace Shaft.Core;

public class CollectiveDispatcher : IDispatcher
{
    private readonly NearestIdleDispatcher _fallback = new();

    public Elevator? Choose(Call call, IReadOnlyList<Elevator> elevators)
    {
        var passing = elevators
            .Where(e => IsOnTheWay(e, call))
            .OrderBy(e => Math.Abs(e.CurrentFloor - call.Floor))
            .ThenBy(e => e.Number)
            .FirstOrDefault();

        return passing ?? _fallback.Choose(call, elevators);
    }

    // Лифт едет в ту же сторону, что и вызов, и ещё не доехал до его этажа.
    private static bool IsOnTheWay(Elevator elevator, Call call) => (elevator.State, call.Dir) switch
    {
        (ElevatorState.MovingUp, Direction.Up) => elevator.CurrentFloor < call.Floor,
        (ElevatorState.MovingDown, Direction.Down) => elevator.CurrentFloor > call.Floor,
        _ => false
    };
}
