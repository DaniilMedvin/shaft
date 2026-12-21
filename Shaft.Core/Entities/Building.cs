using Shaft.Core.Exceptions;

namespace Shaft.Core;

public class Building
{
    public int Floors { get; }
    public IReadOnlyList<Elevator> Elevators { get; }

    public bool IsIdle => _pendingCalls.Count == 0 && Elevators.All(e => e.IsFree);

    private readonly Queue<Call> _pendingCalls = new();
    private readonly IDispatcher _dispatcher;

    public Building(int floors, params Elevator[] elevators)
        : this(floors, new NearestIdleDispatcher(), elevators) { }

    public Building(int floors, IDispatcher dispatcher, params Elevator[] elevators)
    {
        if (elevators.Length == 0)
        {
            throw new ArgumentException("В здании должен быть хотя бы один лифт", nameof(elevators));
        }

        Floors = floors;
        Elevators = elevators;
        _dispatcher = dispatcher;
    }

    public void AddCall(Call call)
    {
        ValidateFloor(call.Floor);
        _pendingCalls.Enqueue(call);
    }

    public void RequestFloor(int elevatorNumber, int floor)
    {
        ValidateFloor(floor);

        var elevator = Elevators.FirstOrDefault(e => e.Number == elevatorNumber)
            ?? throw new InvalidElevatorException(
                $"Лифта {elevatorNumber} нет, допустимы лифты от 1 до {Elevators.Count}");

        elevator.RequestFloor(floor);
    }

    public void Step()
    {
        int waiting = _pendingCalls.Count;
        for (int i = 0; i < waiting; i++)
        {
            var call = _pendingCalls.Dequeue();
            var elevator = _dispatcher.Choose(call, Elevators);
            if (elevator is null)
            {
                // все лифты заняты — вызов ждёт следующего такта
                _pendingCalls.Enqueue(call);
            }
            else
            {
                elevator.RequestFloor(call.Floor);
            }
        }

        foreach (var elevator in Elevators)
        {
            elevator.Step();
        }
    }

    private void ValidateFloor(int floor)
    {
        if (floor < 1 || floor > Floors)
        {
            throw new InvalidFloorException($"Этаж {floor} не существует, допустимы этажи от 1 до {Floors}");
        }
    }
}
