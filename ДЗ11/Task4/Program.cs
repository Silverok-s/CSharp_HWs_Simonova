GameTimer timer = new GameTimer(3);

void TimeIsOver()
{
    Console.WriteLine("Время вышло!");
}

timer.TimeUp += TimeIsOver;

timer.Tick();
timer.Tick();
timer.Tick();