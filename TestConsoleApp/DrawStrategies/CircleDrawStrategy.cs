namespace TestConsoleApp.DrawStrategies;

public class CircleDrawStrategy : IDrawStrategy
{
    private readonly double _radius;
    
    public CircleDrawStrategy(double radius)
    {
        _radius = radius;
    }
    
    public void Draw()
    {
        Console.WriteLine($"Рисую круг с радиусом {_radius}");
        Console.WriteLine("Здесь была бы реальная логика рисования");
    }
}