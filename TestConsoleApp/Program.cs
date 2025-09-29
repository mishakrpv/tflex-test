using System.Text;
using TestConsoleApp.Factories;
using TestConsoleApp.Shapes;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

IShapeFactory shapeFactory = new ShapeFactory();

var shapes = new List<IShape>
{
    shapeFactory.CreateShape("circle", 5.0),
    shapeFactory.CreateShape("triangle", 3.0, 4.0, 5.0),
    shapeFactory.CreateShape("square", 4.0)
};

foreach (var shape in shapes)
{
    shape.Draw();
}

Console.ReadLine();