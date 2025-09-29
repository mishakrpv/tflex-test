using TestConsoleApp.Shapes;

namespace TestConsoleApp.Factories;

public interface IShapeFactory
{
    IShape CreateShape(string shapeType, params double[] parameters);
}