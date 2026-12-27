using System;

static void Expect(bool condition, string rule)
{
    if (!condition)
        throw new InvalidOperationException(rule);
}

var round = new Round();
Expect(round.Active && round.Score == 0 && round.Misses == 0, "New round");
round.Resolve(true);
round.TogglePause();
round.Resolve(false);
round.Resolve(true);
Expect(round.Paused && !round.Active && round.Misses == 0 && round.Score == 1, "Paused collisions ignored");
round.TogglePause();
for (int i = 1; i < 8; i++)
{
    round.Resolve(false);
    Expect(round.Active && round.Misses == i, "Round should continue through seven misses");
    round.Resolve(true);
    Expect(round.Score == i + 1 && round.Misses == i, "Score and misses are independent");
}

round.Resolve(false);
round.TogglePause();
round.Resolve(true);
round.Resolve(false);
Expect(!round.Active && !round.Paused && round.Over && round.Misses == 8 && round.Score == 8, "Game over is final");
var next = new Round();
Expect(next.Active && next.Score == 0 && next.Misses == 0, "Restart resets counters");
Console.WriteLine("Round start, scoring, pause, resume, miss limit and restart passed.");
