namespace Shaft.Core;

public class Elevator
{
    public int Number { get; }
    public int CurrentFloor { get; private set; }
    public ElevatorState State { get; private set; }

    public Elevator(int number)
    {
        Number = number;
        CurrentFloor = 1;
        State = ElevatorState.Idle;
    }
}
