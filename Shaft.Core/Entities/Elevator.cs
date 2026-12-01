namespace Shaft.Core;

public class Elevator
{
    public const int DoorOpenDuration = 3;

    public int Number { get; }
    public int CurrentFloor { get; private set; }
    public ElevatorState State { get; private set; }
    public IReadOnlyCollection<int> RequestedFloors => _requestedFloors;

    private readonly Queue<int> _requestedFloors = new();
    private int? _lastRequestedFloor;
    private int _doorsOpenTicks;

    public Elevator(int number)
    {
        Number = number;
        CurrentFloor = 1;
        State = ElevatorState.Idle;
    }

    public void RequestFloor(int floor)
    {
        if (floor == CurrentFloor && State == ElevatorState.Idle) { OpenDoors(); return; }
        if (floor == CurrentFloor && State == ElevatorState.DoorsOpen) return;

        if (_lastRequestedFloor == floor)
            return;

        _requestedFloors.Enqueue(floor);
        _lastRequestedFloor = floor;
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
                    State = _requestedFloors.Peek() > CurrentFloor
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
        if (CurrentFloor == _requestedFloors.Peek())
        {
            _requestedFloors.Dequeue();
            OpenDoors();

            return true;
        }

        return false;
    }

    private void OpenDoors()
    {
        State = ElevatorState.DoorsOpen;
    }

    private void CloseDoors()
    {
        State = ElevatorState.Idle;
    }
}
