using Shaft.Core;

namespace Shaft;

public sealed class FileLogger : IDisposable
{
    private readonly StreamWriter _writer;
    private readonly Func<int> _currentTick;

    public FileLogger(string path, Func<int> currentTick)
    {
        // AutoFlush: при Ctrl+C using не сработает, а строки уже должны быть в файле
        _writer = new StreamWriter(path, append: false) { AutoFlush = true };
        _currentTick = currentTick;
    }

    public void Attach(Elevator elevator)
    {
        elevator.Arrived += (_, e) => Write($"Лифт {e.ElevatorNumber} прибыл на этаж {e.Floor}");
        elevator.DoorsOpened += (_, e) => Write($"Лифт {e.ElevatorNumber} открыл двери на этаже {e.Floor}");
    }

    private void Write(string message) => _writer.WriteLine($"[такт {_currentTick()}] {message}");

    public void Dispose() => _writer.Dispose();
}
