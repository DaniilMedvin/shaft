using Shaft.Core;
using Shaft.Core.Exceptions;

namespace Shaft;

class Program
{
    private const int TickDelayMs = 500;
    private const int MaxFinalTicks = 1000;
    private const string LogPath = "log.txt";

    private static int _tick;

    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Length != 1)
        {
            Console.WriteLine("Не указан файл сценария. Использование: Shaft <файл-сценария>");
            return 1;
        }

        IReadOnlyList<ScenarioCommand> cmds;
        try
        {
            cmds = ScenarioParser.ParseScenario(File.ReadAllText(args[0]));
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл сценария не найден: {args[0]}");
            return 1;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не удалось прочитать файл сценария: {ex.Message}");
            return 1;
        }
        catch (ScenarioParseException ex)
        {
            Console.WriteLine($"Ошибка в сценарии: {ex.Message}");
            return 1;
        }

        Console.WriteLine($"Прочитано команд: {cmds.Count}");
        Console.WriteLine("Легенда: #N — номер лифта, ↑ едет вверх, ↓ едет вниз, ▣ двери открыты, · стоит, ! ЧС (едет на 1-й); число — этаж, +N — пассажиров в лифте");

        int? floors = null;
        int elevatorCount = 1;
        foreach (var cmd in cmds)
        {
            if (cmd is SetFloorCommand setFloor)
            {
                floors = setFloor.Floors;
            }
            else if (cmd is SetElevatorCommand setElevator)
            {
                elevatorCount = setElevator.Elevators;
            }
        }

        if (floors is null || floors < 1)
        {
            Console.WriteLine("В сценарии нет команды floors с числом этажей от 1");
            return 1;
        }

        if (elevatorCount < 1)
        {
            Console.WriteLine($"Лифтов должно быть хотя бы 1, в сценарии: {elevatorCount}");
            return 1;
        }

        var elevators = Enumerable.Range(1, elevatorCount).Select(n => new Elevator(n)).ToArray();
        IDispatcher dispatcher = new CollectiveDispatcher(); // или new NearestIdleDispatcher()
        var building = new Building(floors.Value, dispatcher, elevators);
        FileLogger logger;
        try
        {
            logger = new FileLogger(LogPath, () => _tick);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось открыть {LogPath}: {ex.Message}");
            return 1;
        }
        using var log = logger; // файл закроется при любом выходе из Main

        foreach (var elevator in elevators)
        {
            elevator.DoorsOpened += (_, e) =>
                Console.WriteLine($"[такт {_tick}] Лифт {e.ElevatorNumber}: этаж {e.Floor}, двери открыты");
            logger.Attach(elevator);
        }

        try
        {
            foreach (var cmd in cmds)
            {
                if (building.IsEmergency && cmd is CallCommand or GoCommand or PassengerCommand)
                {
                    Console.WriteLine($"[т {_tick}] Режим ЧС: команда {cmd} не принята");
                    continue;
                }

                switch (cmd)
                {
                    case EmergencyCommand:
                        building.StartEmergency();
                        Console.WriteLine($"[т {_tick}] Режим ЧС: все лифты едут на 1-й этаж");
                        break;
                    case CallCommand call:
                        building.AddCall(new Call(call.Floor, call.Dir));
                        break;
                    case PassengerCommand passenger:
                        building.AddPassenger(new Passenger(passenger.From, passenger.To, passenger.Weight));
                        break;
                    case GoCommand go:
                        building.RequestFloor(go.ElevatorNum, go.Floor);
                        break;
                    case WaitCommand wait:
                        for (int i = 0; i < wait.TickCount; i++)
                        {
                            Tick(building);
                        }
                        break;
                }
            }
        }
        catch (Exception ex) when (ex is InvalidFloorException or InvalidElevatorException or OverloadException)
        {
            Console.WriteLine($"Ошибка в сценарии: {ex.Message}");
            return 1;
        }

        int ticks = 0;
        while (!building.IsIdle && ticks < MaxFinalTicks)
        {
            Tick(building);
            ticks++;
        }

        if (!building.IsIdle)
        {
            Console.WriteLine($"Лифты не остановились за {MaxFinalTicks} тактов, симуляция прервана");
            return 1;
        }

        Console.WriteLine($"Сценарий выполнен за {_tick} тактов ({dispatcher.GetType().Name})");
        return 0;
    }

    private static void Tick(Building building)
    {
        _tick++;
        building.Step();
        var states = building.Elevators.Select(e =>
            $"#{e.Number} {Symbol(e.State)}{e.CurrentFloor}{(e.Passengers.Count > 0 ? $"+{e.Passengers.Count}" : "")}");
        Console.WriteLine($"[т {_tick}] {string.Join("  ", states)}");
        Thread.Sleep(TickDelayMs);
    }

    private static char Symbol(ElevatorState state) => state switch
    {
        ElevatorState.MovingUp => '↑',
        ElevatorState.MovingDown => '↓',
        ElevatorState.DoorsOpen => '▣',
        ElevatorState.Emergency => '!',
        _ => '·'
    };
}
