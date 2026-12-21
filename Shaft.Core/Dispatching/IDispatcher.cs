namespace Shaft.Core;

public interface IDispatcher
{
    /// <summary>Выбирает лифт для вызова или null, если вызов должен подождать.</summary>
    Elevator? Choose(Call call, IReadOnlyList<Elevator> elevators);
}
