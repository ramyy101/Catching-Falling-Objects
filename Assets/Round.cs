public sealed class Round
{
    public const int MissLimit = 8;
    public int Score { get; private set; }
    public int Misses { get; private set; }
    public bool Paused { get; private set; }
    public bool Over => Misses >= MissLimit;
    public bool Active => !Over && !Paused;

    public void TogglePause()
    {
        if (!Over)
            Paused = !Paused;
    }

    public void Resolve(bool caught)
    {
        if (!Active)
            return;
        if (caught)
            Score++;
        else
            Misses++;
    }
}
