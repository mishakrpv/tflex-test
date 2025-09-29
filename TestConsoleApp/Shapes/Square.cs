using TestConsoleApp.DrawStrategies;

namespace TestConsoleApp.Shapes;

public class Square : Shape
{
    private readonly double _side;
    private readonly IDrawStrategy _drawStrategy;
    
    public Square(double side)
    {
        _side = side;
        _drawStrategy = new SquareDrawStrategy(side);
    }
    
    public override string Name => "Квадрат";
    
    public override void Draw()
    {
        _drawStrategy.Draw();
    }
}