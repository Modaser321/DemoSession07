using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession07
{
    public abstract class Shape
    {

        public string Name { get; set; }

        protected Shape(string name)
        {
            Name = name;
        }
        public abstract double GetArea();
        public abstract double GetPerimeter();

    }
    public class Rectangle : Shape
    {

        public double Width { get; set; }
        public double Height { get; set; }


        public Rectangle(double width, double height) : base("Rectangle")
        {
            Width = width;
            Height = height;
        }
        public override double GetArea()
        {
            return Width * Height;
        }
        public override double GetPerimeter()
        {
            return 2 * (Width + Height);
        }
    }
    public class Circle : Shape
    {
        public double Radius { get; set; }
        public Circle(double radius) : base("Circle")
        {
            Radius = radius;
        }
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

}
