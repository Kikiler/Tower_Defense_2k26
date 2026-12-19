namespace Tower_Defense.Models.Mobs;

public class State(int stateDuration)
{
    public int Timer { get; } = stateDuration;
}