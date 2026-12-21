namespace Shaft.Core;

public interface IDispatcher
{
    Elevator? Choose(Call call, IReadOnlyList<Elevator> elevators);
}
