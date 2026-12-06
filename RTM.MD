# Requirement Traceability Matrix

Cumulative verification and requirement coverage for the COMP2400 GDD.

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
