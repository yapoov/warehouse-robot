# Coding Exercise — Warehouse Picking Robot

**Stack:** .NET 8 / C#
**Format:** Live / pairing session
**Time:** 60–90 minutes. We expect a working core, not a finished product — talk us through your thinking as you go.

---

## Scenario

In our fulfilment warehouse, a robot drives around a grid of shelf locations collecting items for an order. We give it a **pick list** (the SKUs it needs to collect) and a **command file**, and it drives the grid picking items as it goes.

We want you to model this little world, read the commands from a file, run them, and narrate what happens.

---

## The world

The warehouse is defined in a **world file** (`world.txt`) that your program loads. It specifies:

- the grid size — a square grid (6×6 for these runs),
- which cells are **blocked** (racking, no entry),
- which cells are **bins**, and the single SKU each one holds,
- the **pick list** — the SKUs to collect.

Coordinates are `(x, y)` with **(0,0) at the bottom-left**. `x` increases **east**, `y` increases **north**. The robot has a **position** and a **facing** (N/E/S/W); where it starts is given at the top of each command file.

### Commands

The robot is driven by a sequence of single-character commands:

| Command | Meaning |
|---|---|
| `L` | turn left 90° (stays in place) |
| `R` | turn right 90° (stays in place) |
| `M` | move one cell forward in the current facing |
| `P` | pick — if the robot is standing on a bin whose SKU is on the pick list, collect it |

### Rules

- A move that would leave the grid, or move into a blocked cell, is **invalid**: the robot ignores it (stays where it is, keeps its facing) and continues with the next command. Keep a count of ignored commands.
- The robot only collects an item when it executes `P` **while standing on the matching bin**. Driving over a bin does nothing on its own.
- Only SKUs on the pick list should be collected. `P` on a bin whose SKU isn't needed does nothing.

---

## Command file

The command sequence is supplied as a **plain-text file**. Its first line declares the robot's **starting position and facing**:

```
START <x> <y> <facing>
```

where `<facing>` is one of `N E S W` — e.g. `START 0 0 N`. Everything after that is the command body: the characters `L R M P`, which may be separated by spaces, new lines, or both. Ignore blank lines and surrounding whitespace. It's your call how to treat an unexpected character — just make the choice deliberate and tell us what you did.

---

## The world file

`world.txt` is a plain-text file you load at startup. It uses one directive per line; blank lines and `#` comments are ignored:

```
GRID <width> <height>
BLOCKED <x,y> <x,y> ...
BIN <x,y> <SKU>
PICK <SKU> <SKU> ...
```

You're given the `world.txt` to use for all the runs. The robot's starting point does **not** live here — it comes from the command file (below), because it changes per run while the warehouse doesn't.

## The command line

Your program takes the **world file** and the **command file** as command-line arguments and runs the commands against that world, e.g.:

```
dotnet run -- world.txt 01_simple.txt
```

Handle a missing or unreadable file gracefully — a clear message, not a stack trace.

---

## What it should print

A run report that:

- states the robot's **start** position and facing,
- for **each command in turn**, says what happened — turned left/right, moved to (x,y), move ignored (off-grid / blocked), picked a SKU, or pick had no effect,
- states the robot's **end** position and facing,
- lists the **SKUs collected**, any pick-list SKUs **not collected**, and the **count of ignored commands**.

How you structure all of this — the world, the robot, the commands, the parsing, the report — is up to you.

---

## Your warehouse — `world.txt`

This is the `world.txt` provided for all the runs:

```
GRID 6 6

BLOCKED 1,1 1,2 3,3 4,1

BIN 0,3 DGFAB360
BIN 2,4 DGFAB527
BIN 4,4 DGFAB109
BIN 5,5 DGFAB648

PICK DGFAB360 DGFAB527 DGFAB648
```

---

## Sample command files

We've included a few command files to run against, building up from simple to tricky. Use them to check your work — for each, here's where the robot should end up and what it should be carrying. (Your report should print more than this; these are just the headline numbers to check against.)

**`01_simple.txt`** — straight line, one pick.
- Start `(0,0) N` → End `(0,3) N`
- Carrying: `DGFAB360`

**`02_turns.txt`** — non-origin start, turning, two picks.
- Start `(4,5) W` → End `(0,3) W`
- Carrying: `DGFAB527, DGFAB360`

**`03_full_run.txt`** — full route, includes moves that get ignored.
- Start `(0,0) N` → End `(5,5) E`
- Carrying: `DGFAB360, DGFAB527, DGFAB648`

**`04_edge_cases.txt`** — lots of invalid moves and picks that do nothing.
- Start `(0,0) N` → End `(4,4) S`
- Carrying: nothing

---

## Stretch goals (only if there's time — we'll likely just discuss these)

- **A bigger warehouse** — we hand you a 10×10 (or any N×N) `world.txt` instead. Does it just work, or does anything need changing?
- **New command types** — e.g. a `D` to drop an item, or a diagonal move. How much changes?
- **Auto-navigation** — instead of being handed a command file, the robot is given only the pick list and works out its own route. There can be more than one strategy for choosing the route; design so a strategy can be swapped.
- **A second robot** sharing the grid.

We're interested in how cleanly your design absorbs these, not whether you finish them.

---

## What to deliver

- A solution that compiles and runs on .NET 8.
- A command-line entry point that runs the exercise end-to-end and prints a clear, human-readable result.
- **Automated tests.** We care about these — they're part of what we're assessing.
- A short `README` (a few lines): how to build it, how to run it, how to run the tests, and any assumptions or trade-offs you made.

Use any test framework you like (xUnit / NUnit / MSTest). Please don't pull in external libraries for the core logic — we want to see your code.
