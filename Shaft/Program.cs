using Shaft.Core;
using Shaft.Core.Exceptions;

namespace Shaft;

class Program
{
    private const int TickDelayMs = 500;
    private const int MaxFinalTicks = 1000;

    private static int _tick;

    static int Main(string[] args)
    {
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

        int? floors = null;
        foreach (var cmd in cmds)
        {
            if (cmd is SetFloorCommand setFloor)
            {
                floors = setFloor.Floors;
            }
            else if (cmd is SetElevatorCommand setElevator && setElevator.Elevators != 1)
            {
                Console.WriteLine($"Пока поддерживается только 1 лифт, в сценарии: {setElevator.Elevators}");
                return 1;
            }
        }

        if (floors is null)
        {
            Console.WriteLine("В сценарии нет команды floors");
            return 1;
        }

        var building = new Building(floors.Value, new Elevator(1));
        building.Elevator.DoorsOpened += (_, e) =>
            Console.WriteLine($"[такт {_tick}] Лифт {e.ElevatorNumber}: этаж {e.Floor}, двери открыты");

        try
        {
            foreach (var cmd in cmds)
            {
                switch (cmd)
                {
                    case CallCommand call:
                        building.AddCall(new Call(call.Floor, call.Dir));
                        break;
                    case GoCommand go:
                        building.Elevator.RequestFloor(go.Floor);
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
        catch (InvalidFloorException ex)
        {
            Console.WriteLine($"Ошибка в сценарии: {ex.Message}");
            return 1;
        }

        int ticks = 0;
        do
        {
            Tick(building);
            ticks++;
        } while ((building.Elevator.State != ElevatorState.Idle || building.Elevator.RequestedFloors.Count > 0)
                 && ticks < MaxFinalTicks);

        if (ticks >= MaxFinalTicks)
        {
            Console.WriteLine($"Лифт не остановился за {MaxFinalTicks} тактов, симуляция прервана");
            return 1;
        }

        return 0;
    }

    private static void Tick(Building building)
    {
        _tick++;
        building.Step();
        var e = building.Elevator;
        Console.WriteLine($"Лифт {e.Number}: этаж {e.CurrentFloor}, {e.State}, остановки: [{string.Join(", ", e.RequestedFloors)}]");
        Thread.Sleep(TickDelayMs);
    }
}
