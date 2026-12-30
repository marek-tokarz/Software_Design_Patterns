using System;
using System.Collections.Generic;
using System.Text;

namespace AdapterAndDecorator.Vectors
{
    public class Polar2DInheritance : Vector2D
    {
        public Polar2DInheritance(double x, double y) : base(x, y)
        {
        }

        public double getAngle()
        {
            double[] components = getComponents();
            return Math.Atan2(components[1], components[0]);
        }
    }
}