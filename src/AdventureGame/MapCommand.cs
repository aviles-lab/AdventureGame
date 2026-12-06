using static AdventureGame.Room;

namespace AdventureGame;

public sealed class MapCommand : NoArgumentCommand
{
    private static readonly string[] Directions = { NORTH, SOUTH, EAST, WEST };

    public override string Verb => "MAP";

    public override void Execute(Player player, string target)
    {
        player.ObserveCurrentRoom();
        Console.WriteLine("Dungeon map (rooms seen so far, * = current room):");

        foreach (Room room in player.ObservedRooms)
        {
            string marker = ReferenceEquals(room, player.CurrentRoom) ? "*" : " ";
            Console.WriteLine($"  {marker} {room.Name}");

            foreach (string direction in Directions)
            {
                Room? neighbor = room.GetNeighbor(direction);
                if (neighbor is null || !player.ObservedRooms.Contains(neighbor))
                {
                    continue;
                }

                Door? door = room.GetDoor(direction);
                string status = door?.IsLocked == true ? " (locked)" :
                    door is { IsOpen: false } ? " (closed)" :
                    room.FindGuard(direction) is not null ? " (guarded)" : "";
                Console.WriteLine($"      {direction}: {neighbor.Name}{status}");
            }
        }
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You try to make out the map in the dark and hear something creep up behind you.";
    }
}
