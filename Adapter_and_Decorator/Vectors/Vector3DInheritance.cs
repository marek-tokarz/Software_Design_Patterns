using System;
using AdapterAndDecorator.Interfaces;

namespace AdapterAndDecorator.Vectors
{
    public class Vector3DInheritance : Vector2D
    {
        private readonly double z;

        public Vector3DInheritance(double x, double y, double z) : base(x, y)
        {
            this.z = z;
        }

        public override double[] getComponents()
        {
            double[] c = base.getComponents();            // { x, y }
            return new double[] { c[0], c[1], z };
        }

        public override double abs()
        {
            double abs2D = base.abs();                    // √(x² + y²)
            return Math.Sqrt(abs2D * abs2D + z * z);
        }

        public override double cdot(IVector param)
        {
            double[] b = param.getComponents();
            double bz = b.Length > 2 ? b[2] : 0;

            return base.cdot(param) + z * bz;
        }

        public Vector3DInheritance cross(IVector param)
        {
            double[] a = getComponents();
            double[] b = param.getComponents();
            double bz = b.Length > 2 ? b[2] : 0;

            double x = Det2(a[1], a[2], b[1], bz);
            double y = -Det2(a[0], a[2], b[0], bz);
            double newZ = Det2(a[0], a[1], b[0], b[1]);

            return new Vector3DInheritance(x, y, newZ);
        }

        public IVector getSrcV()
        {
            double[] c = base.getComponents();
            return new Vector2D(c[0], c[1]);              // nowy obiekt
        }

        private static double Det2(double p, double q, double r, double s) => p * s - q * r;
    }
}