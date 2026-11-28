public class Program
{
    public static void Main()
    {
        List<Shape> shapes = new List<Shape>
        {
            new Square("Blue", 4),
            new Rectangle("Red", 5, 3),
            new Circle("Green", 2),
            new Square("Yellow", 6),
            new Rectangle("Purple", 2.5, 8)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()} | Area: {shape.GetArea():F2}");
        }
    }
}