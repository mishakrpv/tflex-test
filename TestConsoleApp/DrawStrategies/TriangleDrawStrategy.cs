namespace TestConsoleApp.DrawStrategies;

public class TriangleDrawStrategy : IDrawStrategy
{
    private readonly double _sideA, _sideB, _sideC;
    
    public TriangleDrawStrategy(double sideA, double sideB, double sideC)
    {
        _sideA = sideA;
        _sideB = sideB;
        _sideC = sideC;
    }
    
    public void Draw()
    {
        Console.WriteLine($"Рисую треугольник со сторонами {_sideA}, {_sideB}, {_sideC}");
        Console.WriteLine("Здесь была бы реальная логика рисования");
    }
}