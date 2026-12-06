# Requirement Traceability Matrix

Source: COMP2400 Game Design Document v1.7.0. Section numbers in the evidence column refer to the baseline demonstration in the GDD. The complete build passed 101 xUnit tests and 11 baseline console sequences locally. The public GitHub clone and the recorded video evidence are submission checks. Automated test classes are under `tests/AdventureGame.Tests`.

| Requirement ID | Status | Implementation | Evidence | Notes |
|---|---|---|---|---|
| AGB-FR-001 | Verified locally | Program.Main; Room.Connect | RoomConnectionTests; 9.1 | Dungeon Rooms |
| AGB-FR-002 | Verified locally | Program.ShowRoom; LookCommand | DoorTests; 9.1 | Room Description |
| AGB-FR-003 | Verified locally | Player.TryMove; GoCommand | PlayerTests; 9.1 | Movement |
| AGB-FR-004 | Verified locally | Player.TryMove; GoCommand | PlayerTests, DoorTests; 9.1 | Invalid Movement |
| AGB-FR-005 | Verified locally | Program.HasLight; Program.ShowRoom | DarknessStateTests, LampTests; 9.2 | Dark Rooms |
| AGB-FR-006 | Verified locally | Program.Main; Player.ReturnDirection; ICommand.DescribeInterruptedAttempt | GrueCommandTests, BaselineScenarioTests; 9.2 | Grue Hazard |
| AGB-FR-007 | Verified locally | Lamp.TryUse; Program.HasLight; UseCommand | LampTests, ItemUseTests; 9.2 | Lamp Effect |
| AGB-FR-008 | Verified locally | Room.Items; Room.PlaceItem | ItemTests; 9.1 | Room Items |
| AGB-FR-009 | Verified locally | Player.TryTake; TakeCommand | TakeTests; 9.1 | Take Item |
| AGB-FR-010 | Verified locally | Player.Inventory; Program.ShowInventory | TakeTests, GrueCommandTests; 9.1 | Inventory |
| AGB-FR-011 | Verified locally | Player.TryDrop; DropCommand | TakeTests; 9.1 | Drop Item |
| AGB-FR-012 | Verified locally | UseCommand.Execute; Player.FindItem | LampTests, ItemUseTests; 9.4 | Use Item |
| AGB-FR-013 | Verified locally | Item.TryUse; Lamp; Potion; Weapon | ItemUseTests; 9.1 and 9.4 | Different Item Behavior |
| AGB-FR-014 | Verified locally | Door; TreasureChest; Player.TryMove | DoorTests, TreasureChestTests, BaselineScenarioTests; 9.1 | Locked Objects |
| AGB-FR-015 | Verified locally | Door.TryOpen; TreasureChest.TryOpen | DoorTests, TreasureChestTests; 9.4 | Compatible Keys |
| AGB-FR-016 | Verified locally | IOpenable; Room.FindOpenable; OpenCommand | DoorTests, TreasureChestTests; 9.4 | Openable Objects |
| AGB-FR-017 | Verified locally | IInteractable; InteractCommand; Lever | InteractableTests, LeverTests; 9.1 and 9.4 | Interaction |
| AGB-FR-018 | Verified locally | Room.Goblins; Room.PlaceGoblin | GoblinTests; 9.1 | Room Creatures |
| AGB-FR-019 | Verified locally | Goblin; Player.TryMove; Program.Main | GoblinTests, GrueCommandTests; 9.2 and 9.3 | Creature Behavior |
| AGB-FR-020 | Verified locally | Goblin; Player.ReceiveGoblinAttack; Weapon.TryUse | GoblinTests, ItemUseTests; 9.3 | Creature Consequences |
| AGB-FR-021 | Verified locally | Program.Main; Room.PlaceChest; TreasureChest | TreasureChestTests; 9.1 | Treasure Chest |
| AGB-FR-022 | Verified locally | TreasureChest.TryOpen; Room.PlaceItem | TreasureChestTests; 9.1 | Treasure Access |
| AGB-FR-023 | Verified locally | Player.Carries; Program.Main | GrueCommandTests: Treasure_LockedThenReleasedAndTakenEndsGameInVictory; 9.1 | Victory |
| AGB-FR-024 | Verified locally | Player.Defeat; Player.IsDefeated; Program.Main | GoblinTests, GrueCommandTests; 9.2 and 9.3 | Defeat |
| AGB-FR-025 | Verified locally | Program.Main QUIT branch | InputTests; 9.6 | Quit |
| AGB-RULE-001 | Verified locally | Program.Main; Player; Room; TreasureChest | TakeTests, TreasureChestTests; 9.5 | Object Location |
| AGB-RULE-002 | Verified locally | Player.TryTake; Player.TryDrop | TakeTests; 9.5 | Inventory Transfer |
| AGB-RULE-003 | Verified locally | Room; Door; Lever; Weapon; Player | GrueCommandTests; 9.5 | State Changes Persist |
| AGB-RULE-004 | Verified locally | IOpenable; IInteractable; Item.TryUse | InteractableTests, ItemUseTests; 9.4 | Capability Differences |
| AGB-RULE-005 | Verified locally | Item.TryUse; Lamp.TryUse; Potion.TryUse; Weapon.TryUse | ItemUseTests; 9.4 | Distinct Behavior |
| AGB-NFR-001 | Verified locally | Program.Main; ICommand | Console integration tests; 9.1 | Text Interface |
| AGB-NFR-002 | Verified locally | ICommand implementations; Program.Main | CommandDispatchTests, GrueCommandTests; 9.4 | Clear Feedback |
| AGB-NFR-003 | Verified locally | Program.NormalizeInput; ICommand.HasValidArguments; UseCommand.TryParseArguments | InputTests, CommandDispatchTests, ItemUseTests; 9.4 | Robust Input Handling |
| AGB-NFR-004 | Verified locally | Program.Main deterministic setup; xUnit console command sequences | GrueCommandTests, BaselineScenarioTests, local baseline console sequences; GDD 9.1–9.6 | Deterministic Demonstration |
| AGB-NFR-005 | Verified locally | AdventureGame.sln; README.MD; src and tests projects | Clean local clone restore, build, test, run and publish | Buildability |
| AGB-NFR-006 | Verified locally | ICommand.DescribeInterruptedAttempt; Program.Main | GrueCommandTests; 9.2 | Context-Sensitive Narrative Feedback |

## Lesson 01

Observed verification on .NET 8: 21 xUnit tests and 2 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-001 | Room constructor and `Connect` graph | Implemented at this checkpoint |
| AGB-FR-002 | `ShowRoom(player.CurrentRoom)` on move and "**LOOK**" | Partial at this checkpoint |
| AGB-FR-003 | `Player.TryMove`, "**GO**" dispatch | Partial at this checkpoint |
| AGB-FR-004 | Missing-neighbor and invalid-direction handling | Partial at this checkpoint |
| AGB-NFR-001–003 | Interactive console and input guards | Partial at this checkpoint |
| AGB-RULE-003 | Persistent `CurrentRoom` reference | Partial at this checkpoint |

## Lesson 02

Observed verification on .NET 8: 32 xUnit tests and 2 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-008 | `Room.Items`, `PlaceItem`, `ShowRoom` | Implemented at this checkpoint |
| AGB-FR-009 | `Player.TryTake`, TAKE branch | Implemented at this checkpoint |
| AGB-FR-010 | `Player.Inventory`, `ShowInventory` | Implemented at this checkpoint |
| AGB-FR-011 | `Player.TryDrop`, `Room.PlaceItem`, DROP branch | Implemented at this checkpoint |
| AGB-RULE-001 | Initial placement and transfer operations | Partial at this checkpoint |
| AGB-RULE-002 | `TryTake`, `TryDrop` | Implemented at this checkpoint |
| AGB-RULE-003 | Persistent room and player collections | Partial at this checkpoint |
| AGB-FR-002 | Extended `ShowRoom` | Partial at this checkpoint |
| AGB-FR-001 | Inherited `Room.Connect` | Implemented at this checkpoint |
| AGB-FR-003 | Inherited `TryMove`, GO | Partial at this checkpoint |
| AGB-FR-004 | Inherited `TryMove`, GO | Partial at this checkpoint |
| AGB-NFR-001 | Console command loop | Implemented at this checkpoint |
| AGB-NFR-002 | `TryTake`, `TryDrop`, console messages | Partial at this checkpoint |
| AGB-NFR-003 | Input and target checks, EOF handling | Partial at this checkpoint |

## Lesson 03

Observed verification on .NET 8: 35 xUnit tests and 8 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-005 | `Room.IsLit` and guarded `ShowRoom` | Partial at this checkpoint |
| AGB-FR-006 | `Player.ReturnDirection`, Grue phase before domain effects | Partial at this checkpoint |
| AGB-FR-003–004 | Existing `Player.TryMove` with return tracking | Partial at this checkpoint |
| AGB-FR-024 | Grue defeat exits the command loop | Partial at this checkpoint |
| AGB-FR-002 | Lit-room `ShowRoom`, guarded dark displays | Partial at this checkpoint |
| AGB-NFR-006 | `DescribeGrueEncounter` with command-sensitive text | Implemented at this checkpoint |

## Lesson 04

Observed verification on .NET 8: 37 xUnit tests and 6 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-001–004 | Inherited Room/Player operations; GO and LOOK command classes | Partial at this checkpoint |
| AGB-FR-005–006 | Inherited lighting and return direction; centralized Grue branch | Partial at this checkpoint |
| AGB-FR-008–011; AGB-RULE-001–003 | Player inventory and transfers delegated by TAKE/DROP | Implemented at this checkpoint |
| AGB-FR-024 | Existing Grue termination in `Program.Main` | Partial at this checkpoint |
| AGB-FR-025 | `QUIT` retained in `Program.Main` | Implemented at this checkpoint |
| AGB-NFR-001–003 | Verb lookup, per-command syntax checks, preserved domain errors | Partial at this checkpoint |
| AGB-NFR-006 | `ICommand.DescribeInterruptedAttempt` implementations | Implemented at this checkpoint |
| AGB-NFR-005 | Existing C# application and xUnit solution | Implemented at this checkpoint |

## Lesson 05

Observed verification on .NET 8: 46 xUnit tests and 3 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-002, AGB-FR-005 | `HasLight`, `ShowRoom(Player)`, GO/LOOK display calls | Implemented at this checkpoint |
| AGB-FR-006 | Inline reactivation exception and centralized *Grue* branch | Implemented at this checkpoint |
| AGB-FR-007 | `Lamp.Toggle`, `Player.FindItem`, `UseCommand` | Implemented at this checkpoint |
| AGB-FR-008-011; AGB-RULE-001-003 | Inherited transfer methods and one *Lamp* instance | Implemented at this checkpoint |
| AGB-FR-012-013; AGB-RULE-004-005 | USE grammar and *Lamp*‑specific operation | Partial at this checkpoint |
| AGB-NFR-002-003, AGB-NFR-006 | USE feedback and `DescribeInterruptedAttempt` | Partial at this checkpoint |
| AGB-NFR-005 | Existing application and test solution | Partial at this checkpoint |

## Lesson 06

Observed verification on .NET 8: 55 xUnit tests and 3 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-001–004 | Storage connection, Door association, `Player.TryMove` | Implemented at this checkpoint |
| AGB-FR-014 | `Door.IsLocked`, `Door.IsOpen`, guarded `TryOpen` | Partial at this checkpoint |
| AGB-FR-015 | Compatible Item reference, `Door.TryOpen`, `OpenCommand` | Partial at this checkpoint |
| AGB-FR-016 | Unlocked and repeated Door opening | Partial at this checkpoint |
| AGB-FR-005–007 | Existing `HasLight`, Lamp, command-start hazard | Implemented at this checkpoint |
| AGB-RULE-001–003 | Existing item transfers, shared Door instance, guarded state | Implemented at this checkpoint |
| AGB-RULE-004 | `OpenCommand` ordinary target lookup and Door failures | Partial at this checkpoint |
| AGB-NFR-002–003, AGB-NFR-006 | OPEN feedback, grammar and interrupted-attempt narration | Partial at this checkpoint |
| AGB-NFR-005 | Existing source and test projects | Partial at this checkpoint |

## Lesson 07

Observed verification on .NET 8: 63 xUnit tests and 2 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-017 | Lever, `Room.PlaceLever`, `InteractCommand` | Implemented at this checkpoint |
| AGB-FR-001–004 | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove` | Implemented at this checkpoint |
| AGB-FR-002; AGB-FR-005 | Guarded `ShowRoom(Player)` with Lever status | Implemented at this checkpoint |
| AGB-FR-006; AGB-NFR-006 | Inherited central hazard and new interrupted INTERACT narration | Implemented at this checkpoint |
| AGB-RULE-001; AGB-RULE-003 | Lever placement guard, derived `IsActivated`, persistent Room links | Implemented at this checkpoint |
| AGB-RULE-004; AGB-NFR-002–003 | INTERACT syntax and unsupported-target feedback | Partial at this checkpoint |
| AGB-NFR-005 | Existing source project, tests, and run instructions | Partial at this checkpoint |

## Lesson 08

Observed verification on .NET 8: 74 xUnit tests and 2 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-018 | `Room.Goblins`, `PlaceGoblin`, Workshop Goblin | Partial at this checkpoint |
| AGB-FR-019 | `Goblin.GuardedDirection`, `FindGuard` | Partial at this checkpoint |
| AGB-FR-020 | `Player.ReceiveGoblinAttack`, `Goblin.TryBlockPassage` | Partial at this checkpoint |
| AGB-FR-003–004 | Door-aware, Goblin-aware `Player.TryMove` | Implemented at this checkpoint |
| AGB-FR-024 | `Player.IsDefeated`, Program post-command termination | Implemented at this checkpoint |
| AGB-FR-005–006; AGB-NFR-006 | Guarded room display; existing command-start Grue logic | Implemented at this checkpoint |
| AGB-RULE-003; AGB-NFR-002–003 | Player condition and clear encounter messages | Partial at this checkpoint |
| AGB-NFR-005 | Existing source project, test project, and run instructions | Partial at this checkpoint |

## Lesson 09

Observed verification on .NET 8: 85 xUnit tests and 1 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-012 | `Item.TryUse`, `UseCommand.Execute`, Player inventory selection | Implemented at this checkpoint |
| AGB-FR-013 | Lamp, Potion, and Weapon overrides; Player recovery | Implemented at this checkpoint |
| AGB-FR-020 | `Weapon.TryUse`, `Room.RemoveGoblin`, existing `FindGuard`, `Player.TryMove` | Implemented at this checkpoint |
| AGB-FR-006–007 | Existing Grue check, Lamp exception, Lamp override | Implemented at this checkpoint |
| AGB-FR-009–011; AGB-RULE-001–002 | Room placements and Player TAKE/DROP/consumption | Implemented at this checkpoint |
| AGB-RULE-003–005 | Player and Goblin state transitions; base fallback and overrides | Implemented at this checkpoint |
| AGB-NFR-002–004 | USE feedback; automated and manual scenarios | Partial at this checkpoint |
| AGB-NFR-005 | Cumulative source and build instructions | Partial at this checkpoint |

## Lesson 10

Observed verification on .NET 8: 96 xUnit tests and 2 console scenarios passed.

| GDD reference | Implementation at this checkpoint | Scope |
|---|---|---|
| AGB-FR-021 | `TreasureChest`, `Room.PlaceChest`, Inner Hall setup | Implemented at this checkpoint |
| AGB-FR-022 | `TreasureChest.TryOpen`, `Room.PlaceItem`, inherited TAKE | Implemented at this checkpoint |
| AGB-FR-023 | `Player.Carries(treasure)` in `Program.Main` | Implemented at this checkpoint |
| AGB-FR-014, AGB-FR-015, AGB-FR-016 | `IOpenable`, Door, TreasureChest, OpenCommand | Implemented at this checkpoint |
| AGB-FR-009–011 | `Room.Items`, `Player.TryTake`, `Player.Inventory` | Implemented at this checkpoint |
| AGB-RULE-001–003 | Contained reference, Room collection, Player inventory | Implemented at this checkpoint |
| AGB-RULE-004–005 | `IOpenable` shared capability with distinct implementations | Implemented at this checkpoint |
| AGB-FR-005–006 | Existing Grue check and guarded `ShowRoom(Player)` | Implemented at this checkpoint |
| AGB-FR-020; AGB-FR-024 | Inherited Goblin and Program defeat path | Implemented at this checkpoint |
| AGB-FR-025 | Existing QUIT branch | Implemented at this checkpoint |
| AGB-NFR-002–003 | OPEN error and success feedback | Implemented at this checkpoint |
| AGB-NFR-004 | Full winning route and separate Grue/Goblin/QUIT paths | Partial at this checkpoint |
| AGB-NFR-005 | Existing solution plus build/run commands | Partial at this checkpoint |
