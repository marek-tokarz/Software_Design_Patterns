using System;
using System.Collections.Generic;
using System.Text;
using AdapterAndDecorator.Interfaces;

namespace AdapterAndDecorator.Vectors
{
    public class Vector2D : IVector
    {
        private double x;
        private double y;
        public Vector2D(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public double abs()
        {
            return Math.Sqrt(x * x + y * y);
        }
        public double cdot(IVector v)
        {
            double[] components = v.getComponents();
            return x * components[0] + y * components[1];
        }
        public double[] getComponents()
        {
            return new double[] { x, y };
        }
    }
}