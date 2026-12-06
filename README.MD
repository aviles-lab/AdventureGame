# Adventure Game — The Lost Relic

A C# console game developed through lessons 01–10 of the COMP2400 Adventure Game capstone. Find the lost relic and survive the dungeon. The project uses the instructor's guided lesson examples and adds the baseline routes and optional `MAP` command.

## Build and run

Install Git and the .NET 8 SDK. From a clean checkout, run:

```text
git clone <public GitHub repository URL>
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

Replace the URL with the submission repository URL. If the repository has a different name, use its checkout directory in the second command.

For a framework-dependent deployment:

```text
dotnet publish src/AdventureGame -c Release -o artifacts/publish
dotnet artifacts/publish/AdventureGame.dll
```

The published application requires the .NET 8 runtime. Generated artifacts and IDE/build files are excluded from Git.

## Commands

| Command | Action |
|---|---|
| `LOOK` | Describe the room and its visible contents. |
| `GO NORTH`, `GO SOUTH`, `GO EAST`, `GO WEST` | Attempt to cross an exit. |
| `TAKE <item>`, `DROP <item>` | Move an item between the room and your inventory. |
| `INVENTORY` | List carried items. |
| `USE <item> [ON <target>]` | Use a carried item, with a target where applicable. |
| `OPEN <object>` | Open a door or chest. Locked objects require the compatible key. |
| `INTERACT <object>` | Activate an interactive mechanism. |
| `MAP` | Show observed rooms and their connections. An asterisk marks your current room. |
| `QUIT` | Leave the game. |

Commands accept mixed case and multiword item names. In the dark, retreat by the entrance you actually used or turn on a carried lamp. The game starts fresh on each run.

The [requirements matrix](RTM.MD) maps the GDD to code and evidence.
