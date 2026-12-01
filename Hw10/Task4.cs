using System;

public class GameTimer
{
    private int seconds;
    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        seconds--;

        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

public class Program
{
    static void ShowTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }

    static void Main()
    {
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += ShowTimeUp;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}
