using Shaft.Core.Exceptions;

namespace Shaft.Core;

public class Building
{
    public int Floors { get; }
    public IReadOnlyList<Elevator> Elevators { get; }

    public IReadOnlyList<Passenger> WaitingPassengers => _waiting;
    public bool IsEmergency { get; private set; }

    public bool IsIdle => _pendingCalls.Count == 0 && _waiting.Count == 0 && Elevators.All(e => e.IsFree);

    private readonly Queue<Call> _pendingCalls = new();
    private readonly List<Passenger> _waiting = new();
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

        foreach (var elevator in elevators)
        {
            elevator.DoorsOpened += (_, _) => BoardWaiting(elevator);
        }
    }

    public void AddCall(Call call)
    {
        if (IsEmergency) return;
        ValidateFloor(call.Floor);
        _pendingCalls.Enqueue(call);
    }

    public void AddPassenger(Passenger passenger)
    {
        if (IsEmergency) return;
        ValidateFloor(passenger.From);
        ValidateFloor(passenger.To);

        if (passenger.From == passenger.To)
        {
            throw new InvalidFloorException($"Пассажир уже на этаже {passenger.To}, ехать некуда");
        }

        int maxCapacity = Elevators.Max(e => e.Capacity);
        if (passenger.Weight > maxCapacity)
        {
            throw new OverloadException(
                $"Пассажир весом {passenger.Weight} кг не влезет ни в один лифт (максимум {maxCapacity} кг)");
        }

        _waiting.Add(passenger);
    }

    public void RequestFloor(int elevatorNumber, int floor)
    {
        if (IsEmergency) return;
        ValidateFloor(floor);

        var elevator = Elevators.FirstOrDefault(e => e.Number == elevatorNumber)
            ?? throw new InvalidElevatorException(
                $"Лифта {elevatorNumber} нет, допустимы лифты от 1 до {Elevators.Count}");

        elevator.RequestFloor(floor);
    }

    // Все лифты едут на 1-й без остановок, вызовы и ждущие пассажиры сбрасываются, новые не принимаются.
    public void StartEmergency()
    {
        IsEmergency = true;
        _pendingCalls.Clear();
        _waiting.Clear();
        foreach (var elevator in Elevators)
        {
            elevator.StartEmergency();
        }
    }

    public void Step()
    {
        CallForWaitingPassengers();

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

    private void BoardWaiting(Elevator elevator)
    {
        foreach (var passenger in _waiting.Where(p => p.From == elevator.CurrentFloor).ToList())
        {
            try
            {
                elevator.Board(passenger);
                _waiting.Remove(passenger);
            }
            catch (OverloadException)
            {
                // не влез — остаётся ждать, CallForWaitingPassengers позовёт другой лифт
            }
        }
    }

    // Вызов нужен, только если к этажу пассажира ещё никто не едет и там не стоит лифт с открытыми дверями.
    private void CallForWaitingPassengers()
    {
        foreach (var passenger in _waiting)
        {
            var call = new Call(passenger.From, passenger.Dir);
            bool served = _pendingCalls.Contains(call) || Elevators.Any(e =>
                e.RequestedFloors.Contains(passenger.From)
                || (e.State == ElevatorState.DoorsOpen && e.CurrentFloor == passenger.From));

            if (!served)
            {
                _pendingCalls.Enqueue(call);
            }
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
