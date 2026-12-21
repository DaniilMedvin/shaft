namespace Shaft.Core;

public class NearestIdleDispatcher : IDispatcher
{
    public Elevator? Choose(Call call, IReadOnlyList<Elevator> elevators)
    {
        return elevators
            .Where(e => e.IsFree)
            .OrderBy(e => Math.Abs(e.CurrentFloor - call.Floor))
            .ThenBy(e => e.Number)
            .FirstOrDefault();
    }
}
