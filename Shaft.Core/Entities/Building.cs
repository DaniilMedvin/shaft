namespace Shaft.Core;

public class Building
{
    public int Floors { get; }
    public Elevator Elevator { get; }

    private readonly Queue<Call> _pendingCalls = new();

    public Building(int floors, Elevator elevator)
    {
        Floors = floors;
        Elevator = elevator;
    }

    public void AddCall(Call call) => _pendingCalls.Enqueue(call);

    public void Step()
    {
        while (_pendingCalls.TryDequeue(out var call))
            Elevator.RequestFloor(call.Floor);

        Elevator.Step();
    }
}
