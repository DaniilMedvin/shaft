namespace Shaft.Core;

public abstract record ScenarioCommand();

public record SetFloorCommand(int Floors) : ScenarioCommand;

public record SetElevatorCommand(int Elevators) : ScenarioCommand;

public record CallCommand(int Floor, Direction Dir) : ScenarioCommand;

public record GoCommand(int ElevatorNum, int Floor) : ScenarioCommand;

public record WaitCommand(int TickCount) : ScenarioCommand;

public record PassengerCommand(int From, int To, int Weight) : ScenarioCommand;

public record EmergencyCommand() : ScenarioCommand;
