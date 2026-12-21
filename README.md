# Shaft — elevator simulator

**English** | [Русский](README.ru.md)

A console simulator of a building with elevators. Calls are read from a scenario file, the simulation runs in ticks, and each tick prints one line to the console: where every elevator is and what it is doing.

A C# learning project based on the [Elevator App](https://github.com/florinpop17/app-ideas/blob/master/Projects/3-Advanced/Elevator-App.md) idea.

## Features

- A building with any number of floors and elevators.
- Hall calls (`call`) and cabin buttons (`go`).
- Two dispatchers to choose from: nearest free elevator and an elevator already on its way.
- Passengers with weight, elevator capacity and overload.
- Emergency mode: all elevators go to floor 1.
- Event log in `log.txt`.
- Clear scenario errors with a line number; the program does not crash.

## Getting started

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/DaniilMedvin/Shaft.git
cd Shaft
dotnet run --project Shaft -- scenario-multi.txt
```

The argument is the path to a scenario file. The repository has two examples:

- `scenario.txt` — one elevator, three calls and a cabin button;
- `scenario-multi.txt` — three elevators and six calls.

Tests:

```bash
dotnet test
```

## Scenario format

One command per line. Empty lines and everything after `#` are skipped; case does not matter.

| Command | What it does |
|---|---|
| `floors N` | the building has N floors (required) |
| `elevators N` | N elevators, 1 by default |
| `call F up` / `call F down` | a call from floor F going up or down |
| `go E F` | someone in elevator E pressed the button for floor F |
| `passenger F T W` | a passenger weighing W kg appears on floor F and wants to go to floor T |
| `wait N` | N ticks without new commands |
| `emergency` | emergency mode: all elevators go to floor 1 without stops and open their doors; new commands are not accepted |

`floors` and `elevators` apply before the simulation starts, wherever they are in the file. Other commands run in order. Commands between two `wait`s arrive in the same tick. After the last command the simulation runs until every elevator is free.

Example (`scenario-multi.txt`):

```
floors 12
elevators 3
call 4 up
call 9 down
wait 2
call 6 up
call 2 up
wait 3
go 1 10
call 11 down
wait 2
call 7 down
```

## Sample output

The console output is in Russian:

```
Легенда: #N — номер лифта, ↑ едет вверх, ↓ едет вниз, ▣ двери открыты, · стоит, ! ЧС (едет на 1-й); число — этаж, +N — пассажиров в лифте
[т 1] #1 ↑1  #2 ↑1  #3 ·1
[т 2] #1 ↑2  #2 ↑2  #3 ·1
[т 3] #1 ↑3  #2 ↑3  #3 ↑1
[такт 4] Лифт 1: этаж 4, двери открыты
[такт 4] Лифт 3: этаж 2, двери открыты
[т 4] #1 ▣4  #2 ↑4  #3 ▣2
...
[т 21] #1 ·10  #2 ·7  #3 ·11
Сценарий выполнен за 21 тактов (CollectiveDispatcher)
```

How to read it:

- `[т 7]` — tick number.
- `#2 ↑4` — elevator 2 is on floor 4.
- The symbol before the floor is the state: `↑` moving up, `↓` moving down, `▣` doors open, `·` idle, `!` emergency (going to floor 1).
- `+N` after the floor — passengers inside.

Lines `[такт N] Лифт ...` are "doors opened" events. The same events, plus arrivals at floors, are written to `log.txt` in the current folder:

```
[такт 4] Лифт 1 прибыл на этаж 4
[такт 4] Лифт 1 открыл двери на этаже 4
```

If the scenario has an error, the program prints it and exits with code 1. For example: `Ошибка в сценарии: Строка 3: не удалось разобрать команду «call 3 left»` ("Scenario error: line 3: could not parse command").

## How it works

- An elevator moves one floor per tick and keeps its doors open for 3 ticks. It serves stops in floor order. The state table is in `CLAUDE.md` (in Russian).
- A dispatcher (`IDispatcher`) assigns calls to elevators:
  - `NearestIdleDispatcher` — the nearest free elevator; if none is free, the call waits;
  - `CollectiveDispatcher` — first an elevator moving toward the call in the same direction that has not passed its floor yet, otherwise the nearest free one.
- Elevator capacity is 400 kg. A passenger who does not fit waits for the next elevator.

### Switching the dispatcher

One line in `Shaft/Program.cs`: replace `new CollectiveDispatcher()` with `new NearestIdleDispatcher()`.

```csharp
IDispatcher dispatcher = new CollectiveDispatcher();
```

On `scenario-multi.txt` the collective dispatcher finishes in 21 ticks, the nearest-idle one in 24.

## Project structure

```
Shaft.Core/    all logic: Building, Elevator, dispatchers, scenario parser; no Console and no time
Shaft/         console app: reads the scenario, runs ticks, prints, writes log.txt
Shaft.Tests/   xUnit tests for Shaft.Core
```

## Not implemented

- No interactive input or GUI: scenarios come from a file only.
- Only the dispatcher uses the call direction (`up`/`down`). The elevator itself serves stops in floor order, so a passenger may board an elevator that first goes the other way.
- All elevators have the same capacity, and the scenario cannot change it.
- There is no way out of emergency mode before the scenario ends.
- The pause between ticks (500 ms) is set in code, not by an argument.
