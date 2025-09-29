using TestConsoleApp.Shapes;

namespace TestConsoleApp.Factories;

public class ShapeFactory : IShapeFactory
{
    public IShape CreateShape(string shapeType, params double[] parameters)
    {
        switch (shapeType.ToLower())
        {
            case "circle":
                if (parameters.Length == 1)
                    return new Circle(parameters[0]);
                break;
            
            case "triangle":
                if (parameters.Length == 3)
                    return new Triangle(parameters[0], parameters[1], parameters[2]);
                break;
            
            case "square":
                if (parameters.Length == 1)
                    return new Square(parameters[0]);
                break;
        }
    
        throw new ArgumentException($"Неизвестный тип фигуры или неверные параметры: {shapeType}");
    }
}