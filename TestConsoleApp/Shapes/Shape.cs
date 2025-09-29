namespace TestConsoleApp.Shapes;

public abstract class Shape : IShape
{
    public abstract string Name { get; }

    public abstract void Draw();
    
    public override string ToString() => Name;
}