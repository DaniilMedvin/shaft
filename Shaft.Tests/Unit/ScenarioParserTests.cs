using Shaft.Core;
using Shaft.Core.Exceptions;

namespace Shaft.Tests.Unit;

public class ScenarioParserTests
{
    [Fact]
    public void TryParse_FloorsLine_ReturnsSetFloorCommand()
    {
        string cmd = "floors 2";

        ScenarioParser.TryParse(cmd, out var floorCommand);

        Assert.Equal(new SetFloorCommand(2), floorCommand);
    }

    [Fact]
    public void TryParse_ElevatorsLine_ReturnsSetElevatorCommand()
    {
        string cmd = "elevators 2";

        ScenarioParser.TryParse(cmd, out var elevatorsCommand);

        Assert.Equal(new SetElevatorCommand(2), elevatorsCommand);
    }

    [Fact]
    public void TryParse_CallUpLine_ReturnsCallCommandWithUp()
    {
        string cmd = "call 3 up";

        ScenarioParser.TryParse(cmd, out var callCommand);

        Assert.Equal(new CallCommand(3, Direction.Up), callCommand);
    }

    [Fact]
    public void TryParse_CallDownLine_ReturnsCallCommandWithDown()
    {
        string cmd = "call 3 down";

        ScenarioParser.TryParse(cmd, out var callCommand);

        Assert.Equal(new CallCommand(3, Direction.Down), callCommand);
    }

    [Fact]
    public void TryParse_GoLine_ReturnsGoCommand()
    {
        string cmd = "go 1 5";

        ScenarioParser.TryParse(cmd, out var goCommand);

        Assert.Equal(new GoCommand(1, 5), goCommand);
    }

    [Fact]
    public void TryParse_WaitLine_ReturnsWaitCommand()
    {
        string cmd = "wait 2";

        ScenarioParser.TryParse(cmd, out var waitCommand);

        Assert.Equal(new WaitCommand(2), waitCommand);
    }

    [Fact]
    public void TryParse_EmptyLine_ReturnsTrueAndNullCommand()
    {
        string cmd = "";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.True(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_CommentLine_ReturnsTrueAndNullCommand()
    {
        string cmd = "# comment";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.True(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_LineWithTrailingComment_IgnoresComment()
    {
        string cmd = "floors 2 # comment";

        bool result = ScenarioParser.TryParse(cmd, out var floorsCommand);

        Assert.True(result);
        Assert.Equal(new SetFloorCommand(2), floorsCommand);
    }

    [Fact]
    public void TryParse_UpperCaseCommand_ParsesIgnoringCase()
    {
        string cmd = "FLOORS 2";

        ScenarioParser.TryParse(cmd, out var floorsCommand);

        Assert.Equal(new SetFloorCommand(2), floorsCommand);
    }

    [Fact]
    public void TryParse_UnknownCommand_ReturnsFalse()
    {
        string cmd = "invalidCommand";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.False(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_WrongArgumentCount_ReturnsFalse()
    {
        string cmd = "floors 2 999";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.False(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_NonNumericArgument_ReturnsFalse()
    {
        string cmd = "floors two";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.False(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_InvalidDirection_ReturnsFalse()
    {
        string cmd = "call 3 left";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.False(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_PassengerLine_ReturnsPassengerCommand()
    {
        string cmd = "passenger 3 8 80";

        ScenarioParser.TryParse(cmd, out var passengerCommand);

        Assert.Equal(new PassengerCommand(3, 8, 80), passengerCommand);
    }

    [Fact]
    public void TryParse_PassengerZeroWeight_ReturnsFalse()
    {
        string cmd = "passenger 3 8 0";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.False(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void TryParse_EmergencyLine_ReturnsEmergencyCommand()
    {
        string cmd = "emergency";

        ScenarioParser.TryParse(cmd, out var emergencyCommand);

        Assert.Equal(new EmergencyCommand(), emergencyCommand);
    }

    [Fact]
    public void TryParse_EmergencyWithArgument_ReturnsFalse()
    {
        string cmd = "emergency 5";

        bool result = ScenarioParser.TryParse(cmd, out var nullCommand);

        Assert.False(result);
        Assert.Null(nullCommand);
    }

    [Fact]
    public void ParseScenario_ValidScenario_ReturnsCommandsInOrder()
    {
        string cmds = "floors 2\n elevators 2";

        var result = ScenarioParser.ParseScenario(cmds);

        Assert.Equivalent(new List<ScenarioCommand> { new SetFloorCommand(2), new SetElevatorCommand(2) }, result, strict: true);
    }

    [Fact]
    public void ParseScenario_ScenarioWithCommentsAndEmptyLines_SkipsThem()
    {
        string cmds = "floors 2\n       \n # comment \n elevators 2";

        var result = ScenarioParser.ParseScenario(cmds);

        Assert.Equivalent(new List<ScenarioCommand> { new SetFloorCommand(2), new SetElevatorCommand(2) }, result, strict: true);
    }

    [Fact]
    public void ParseScenario_InvalidLine_ThrowsScenarioParseException()
    {
        string invalidCmds = "invalidCommand";

        Assert.Throws<ScenarioParseException>(() => ScenarioParser.ParseScenario(invalidCmds));
    }

    [Fact]
    public void ParseScenario_InvalidLine_ExceptionContainsLineNumber()
    {
        string invalidCmds = "floors 2\n invalidCommand";

        var ex = Assert.Throws<ScenarioParseException>(() => ScenarioParser.ParseScenario(invalidCmds));

        Assert.Equal(2, ex.Line);
    }

    [Fact]
    public void ParseScenario_InvalidLineAfterComment_LineNumberCountsComment()
    {
        string invalidCmds = "# comment\n invalidCommand";

        var ex = Assert.Throws<ScenarioParseException>(() => ScenarioParser.ParseScenario(invalidCmds));

        Assert.Equal(2, ex.Line);
    }

    [Fact]
    public void ParseScenario_InvalidLineAfterEmptyLine_LineNumberCountsEmptyLine()
    {
        string invalidCmds = "floors 2\n\ninvalidCommand";

        var ex = Assert.Throws<ScenarioParseException>(() => ScenarioParser.ParseScenario(invalidCmds));

        Assert.Equal(3, ex.Line);
        Assert.Contains("3", ex.Message);
    }
}
