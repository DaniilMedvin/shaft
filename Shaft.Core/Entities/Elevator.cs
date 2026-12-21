using Shaft.Core.Exceptions;

namespace Shaft.Core;

public class Elevator
{
    public const int DoorOpenDuration = 3;
    public const int DefaultCapacity = 400;

    public int Number { get; }
    public int CurrentFloor { get; private set; }
    public ElevatorState State { get; private set; }
    public IReadOnlyCollection<int> RequestedFloors => _requestedFloors;
    public bool IsFree => State == ElevatorState.Idle && _requestedFloors.Count == 0;
    public int Capacity { get; }
    public int Load => _passengers.Sum(p => p.Weight);
    public IReadOnlyList<Passenger> Passengers => _passengers;
    public bool IsInEmergency { get; private set; }
    public event EventHandler<ElevatorEventArgs>? DoorsOpened;
    public event EventHandler<ElevatorEventArgs>? Arrived;

    private readonly SortedSet<int> _requestedFloors = new();
    private readonly List<Passenger> _passengers = new();
    private int _doorsOpenTicks;

    public Elevator(int number, int capacity = DefaultCapacity)
    {
        Number = number;
        Capacity = capacity;
        CurrentFloor = 1;
        State = ElevatorState.Idle;
    }

    public void RequestFloor(int floor)
    {
        if (IsInEmergency) return;
        if (floor == CurrentFloor && State == ElevatorState.Idle) { OpenDoors(); return; }
        if (floor == CurrentFloor && State == ElevatorState.DoorsOpen) return;

        _requestedFloors.Add(floor);
    }

    public void Board(Passenger passenger)
    {
        if (Load + passenger.Weight > Capacity)
        {
            throw new OverloadException(
                $"Лифт {Number} перегружен: {Load} + {passenger.Weight} кг больше {Capacity} кг");
        }

        _passengers.Add(passenger);
        RequestFloor(passenger.To);
    }

    public void StartEmergency()
    {
        IsInEmergency = true;
        _requestedFloors.Clear();
        _doorsOpenTicks = 0;
        State = ElevatorState.Emergency;
    }

    public void Step()
    {
        switch (State)
        {
            case ElevatorState.Idle:
                if (_requestedFloors.Count == 0)
                    break;

                if (!TryOpenIfTargetFloor())
                {
                    State = _requestedFloors.Max > CurrentFloor
                        ? ElevatorState.MovingUp
                        : ElevatorState.MovingDown;
                }
                break;

            case ElevatorState.MovingUp:
                CurrentFloor++;
                TryOpenIfTargetFloor();
                break;

            case ElevatorState.MovingDown:
                CurrentFloor--;
                TryOpenIfTargetFloor();
                break;

            case ElevatorState.Emergency:
                if (CurrentFloor > 1)
                {
                    CurrentFloor--;
                }

                if (CurrentFloor == 1)
                {
                    Arrived?.Invoke(this, new ElevatorEventArgs(Number, CurrentFloor));
                    OpenDoors();
                }
                break;

            case ElevatorState.DoorsOpen:
                _doorsOpenTicks++;
                if (_doorsOpenTicks >= DoorOpenDuration)
                {
                    CloseDoors();
                    _doorsOpenTicks = 0;
                }
                break;
        }
    }
    private bool TryOpenIfTargetFloor()
    {
        if (!_requestedFloors.Remove(CurrentFloor))
            return false;

        Arrived?.Invoke(this, new ElevatorEventArgs(Number, CurrentFloor));
        OpenDoors();
        return true;
    }

    private void OpenDoors()
    {
        // при ЧС выходят все, иначе — только те, кому сюда
        _passengers.RemoveAll(p => IsInEmergency || p.To == CurrentFloor);
        State = ElevatorState.DoorsOpen;
        DoorsOpened?.Invoke(this, new ElevatorEventArgs(Number, CurrentFloor));
    }

    private void CloseDoors()
    {
        State = ElevatorState.Idle;
    }
}
