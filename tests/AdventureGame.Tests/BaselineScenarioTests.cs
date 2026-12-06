using static AdventureGame.Tests.GrueCommandTests;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class BaselineScenarioTests
{
    private static readonly string[] ToStorage =
    {
        "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
        "GO SOUTH", "OPEN IRON DOOR", "GO EAST"
    };

    [Fact]
    public void UnlockedWoodenDoorBlocksPassageUntilOpenedWithoutAKey()
    {
        string output = Play(ToStorage.Concat(new[]
        {
            "DROP IRON KEY", "INVENTORY", "GO SOUTH",
            "OPEN WOODEN DOOR", "GO SOUTH", "GO NORTH", "OPEN WOODEN DOOR", "QUIT"
        }).ToArray());

        AssertInOrder(output, "Wooden Door (closed)", "You drop the Iron Key.",
            "The Wooden Door is closed. You cannot pass.", "You open the Wooden Door.",
            "You move SOUTH to Pantry.", "You move NORTH to Storage.",
            "The Wooden Door is already open.", "You leave the dungeon.");
    }

    [Fact]
    public void AvailableExitDoesNotMakeItASafeRetreatInDarkness()
    {
        string output = Play(new[]
        {
            "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "USE LAMP", "GO EAST"
        });

        AssertInOrder(output, "EAST: Alcove", "The room falls dark.", "A Grue devours you.");
        Assert.DoesNotContain("You move EAST to Alcove.", output);
    }

    [Theory]
    [InlineData("TAKE LAMP")]
    [InlineData("USE LAMP")]
    public void DroppedUnlitLampCannotBeTakenOrUsedInDarkness(string command)
    {
        string output = Play(ToStorage.Concat(new[]
        {
            "OPEN WOODEN DOOR", "GO SOUTH", "TAKE SPARE LAMP", "USE SPARE LAMP",
            "USE LAMP", "GO NORTH", "GO WEST", "GO NORTH", "DROP LAMP",
            "USE SPARE LAMP", command
        }).ToArray());

        AssertInOrder(output, "You drop the Lamp.", "The room falls dark.", "A Grue devours you.");
        Assert.Equal(1, output.Split("You take the Lamp.").Length - 1);
        Assert.DoesNotContain("You are not carrying LAMP.", output);
    }

    [Fact]
    public void MapExpandsWithExplorationAndMarksCurrentRoom()
    {
        string output = Play(new[] { "MAP", "GO EAST", "MAP", "GO NORTH", "MAP", "QUIT" });

        AssertInOrder(output, "* Entrance", "You move EAST to Gallery.", "* Gallery",
            "You move NORTH to Archive.", "A Grue devours you.");
        Assert.DoesNotContain("* Archive", output);
        Assert.DoesNotContain("You leave the dungeon.", output);
    }

    private static void AssertInOrder(string output, params string[] messages)
    {
        int offset = 0;
        foreach (string message in messages)
        {
            int index = output.IndexOf(message, offset, StringComparison.Ordinal);
            Assert.True(index >= 0, $"Expected '{message}' after position {offset}.\n{output}");
            offset = index + message.Length;
        }
    }
}
