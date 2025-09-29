using TestConsoleApp.DrawStrategies;

namespace TestConsoleApp.Shapes;

public class Triangle : Shape
{
    private readonly double _sideA, _sideB, _sideC;
    private readonly IDrawStrategy _drawStrategy;
    
    public Triangle(double sideA, double sideB, double sideC)
    {
        _sideA = sideA;
        _sideB = sideB;
        _sideC = sideC;
        _drawStrategy = new TriangleDrawStrategy(sideA, sideB, sideC);
    }
    
    public override string Name => "Треугольник";
    
    public override void Draw()
    {
        _drawStrategy.Draw();
    }
}