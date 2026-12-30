using System;
using AdapterAndDecorator.Interfaces;
using AdapterAndDecorator.Vectors;

namespace AdapterAndDecorator.Decorators
{
    public class Vector3DDecorator : IVector
    {
        private readonly IVector srcVector;
        private readonly double z;

        public Vector3DDecorator(IVector srcVector, double z)
        {
            this.srcVector = srcVector;
            this.z = z;
        }

        public double[] getComponents()
        {
            double[] c = srcVector.getComponents();
            return new double[] { c[0], c[1], z };
        }

        public double abs()
        {
            double[] c = getComponents();
            return Math.Sqrt(c[0] * c[0] + c[1] * c[1] + c[2] * c[2]);
        }

        public double cdot(IVector param)
        {
            double[] a = getComponents();
            double[] b = param.getComponents();
            double bz = b.Length > 2 ? b[2] : 0;     // wektor 2D ma z = 0

            return a[0] * b[0] + a[1] * b[1] + a[2] * bz;
        }

        public Vector3DDecorator cross(IVector param)
        {
            double[] a = getComponents();
            double[] b = param.getComponents();
            double bz = b.Length > 2 ? b[2] : 0;

            double x = a[1] * bz - a[2] * b[1];
            double y = a[2] * b[0] - a[0] * bz;
            double newZ = a[0] * b[1] - a[1] * b[0];

            return new Vector3DDecorator(new Vector2D(x, y), newZ);
        }

        public IVector getSrcV() => srcVector;
    }
}