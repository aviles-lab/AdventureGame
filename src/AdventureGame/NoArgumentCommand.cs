namespace AdventureGame;

public abstract class NoArgumentCommand : ICommand
{
    public abstract string Verb { get; }

    public bool HasValidArguments(string[] words, out string message)
    {
        if (words.Length == 1)
        {
            message = string.Empty;
            return true;
        }

        message = $"{Verb} takes no arguments.";
        return false;
    }

    public abstract void Execute(Player player, string target);
    public abstract string DescribeInterruptedAttempt();
}
