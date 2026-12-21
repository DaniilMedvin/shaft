using Shaft.Core.Exceptions;

namespace Shaft.Core;

public static class ScenarioParser
{
    public static bool TryParse(string value, out ScenarioCommand? command)
    {
        string trimmed = value.Trim();

        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
        {
            command = null;
            return true;
        }

        int index = trimmed.IndexOf('#');
        string cleaned = index >= 0
            ? trimmed[..index]
            : trimmed;

        string[] parts = cleaned.Split(" ", StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.ToLowerInvariant())
            .ToArray();
        string cmd = parts[0];

        switch (cmd)
        {
            case "floors":
                {
                    if (parts.Length != 2)
                    {
                        command = null;
                        return false;
                    }

                    if (!int.TryParse(parts[1], out var floors))
                    {
                        command = null;
                        return false;
                    }

                    command = new SetFloorCommand(floors);
                    return true;
                }
            case "elevators":
                {
                    if (parts.Length != 2)
                    {
                        command = null;
                        return false;
                    }

                    if (!int.TryParse(parts[1], out var elevators))
                    {
                        command = null;
                        return false;
                    }

                    command = new SetElevatorCommand(elevators);
                    return true;
                }

            case "call":
                {
                    if (parts.Length != 3)
                    {
                        command = null;
                        return false;
                    }

                    if (!int.TryParse(parts[1], out var floor))
                    {
                        command = null;
                        return false;
                    }

                    if (!Enum.TryParse<Direction>(parts[2], ignoreCase: true, out var direction))
                    {
                        command = null;
                        return false;
                    }

                    command = new CallCommand(floor, direction);
                    return true;
                }

            case "go":
                {
                    if (parts.Length != 3)
                    {
                        command = null;
                        return false;
                    }

                    if (!int.TryParse(parts[1], out var elevator))
                    {
                        command = null;
                        return false;
                    }

                    if (!int.TryParse(parts[2], out var floor))
                    {
                        command = null;
                        return false;
                    }

                    command = new GoCommand(elevator, floor);
                    return true;
                }

            case "wait":
                {
                    if (parts.Length != 2)
                    {
                        command = null;
                        return false;
                    }

                    if (!int.TryParse(parts[1], out var ticks))
                    {
                        command = null;
                        return false;
                    }

                    command = new WaitCommand(ticks);
                    return true;
                }

            case "passenger":
                {
                    if (parts.Length != 4
                        || !int.TryParse(parts[1], out var from)
                        || !int.TryParse(parts[2], out var to)
                        || !int.TryParse(parts[3], out var weight)
                        || weight <= 0)
                    {
                        command = null;
                        return false;
                    }

                    command = new PassengerCommand(from, to, weight);
                    return true;
                }

            case "emergency":
                command = parts.Length == 1 ? new EmergencyCommand() : null;
                return command is not null;

            default:
                command = null;
                return false;
        }
    }

    public static IReadOnlyList<ScenarioCommand> ParseScenario(string scenario)
    {
        if (string.IsNullOrWhiteSpace(scenario))
        {
            return Array.Empty<ScenarioCommand>();
        }

        string[] lines = scenario.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

        List<ScenarioCommand> cmds = new List<ScenarioCommand>(lines.Length);

        for (int i = 0; i < lines.Length; i++)
        {
            if (!TryParse(lines[i], out var command))
            {
                throw new ScenarioParseException(
                    $"Строка {i + 1}: не удалось разобрать команду «{lines[i].Trim()}»", i + 1);
            }

            if (command is not null)
            {
                cmds.Add(command);
            }
        }

        return cmds;
    }
}
