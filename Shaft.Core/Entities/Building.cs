namespace Shaft.Core;

public class Building
{
    public int Floors { get; }
    public Elevator Elevator { get; }

    public Building(int floors, Elevator elevator)
    {
        Floors = floors;
        Elevator = elevator;
    }

    public void Step()
    {
        Elevator.Step();
    }
}
