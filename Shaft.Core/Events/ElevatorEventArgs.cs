namespace Shaft.Core;

public class ElevatorEventArgs : EventArgs
{
    public int ElevatorNumber { get; }
    public int Floor { get; }

    public ElevatorEventArgs(int elevatorNumber, int floor)
    {
        ElevatorNumber = elevatorNumber;
        Floor = floor;
    }
}
