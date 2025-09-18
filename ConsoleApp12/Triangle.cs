namespace ConsoleApp12
{
    public class Triangle : Figure
    {
        public double Base { get; set; }
        public double Height { get; set; }

        public Triangle(double @base, double height)
        {
            Base = @base;
            Height = height;
        }

        public override double Area()
        {
            return 0.5 * Base * Height;
        }
    }
}