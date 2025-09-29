namespace TestConsoleApp.DrawStrategies;

public class SquareDrawStrategy : IDrawStrategy
{
    private readonly double _side;
    
    public SquareDrawStrategy(double side)
    {
        _side = side;
    }
    
    public void Draw()
    {
        Console.WriteLine($"Рисую квадрат со стороной {_side}");
        Console.WriteLine("Здесь была бы реальная логика рисования");
    }
}