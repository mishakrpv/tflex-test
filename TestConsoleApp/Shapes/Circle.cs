using TestConsoleApp.DrawStrategies;

namespace TestConsoleApp.Shapes;

public class Circle : Shape
{
    private readonly double _radius;
    private readonly IDrawStrategy _drawStrategy;
    
    public Circle(double radius)
    {
        _radius = radius;
        _drawStrategy = new CircleDrawStrategy(radius);
    }

    public override string Name => "Круг";
    
    public override void Draw()
    {
        _drawStrategy.Draw();
    }
}