using System;
using AdapterAndDecorator.Interfaces;
using AdapterAndDecorator.Vectors;

namespace AdapterAndDecorator.Adapters
{
    public class Polar2DAdapter : IPolar2D, IVector
    {
        private readonly Vector2D srcVector;

        public Polar2DAdapter(Vector2D srcVector)
        {
            this.srcVector = srcVector;
        }

        public double abs()
        {
            return srcVector.abs();
        }

        public double cdot(IVector param)
        {
            return srcVector.cdot(param);
        }


        public double[] getComponents()
        {
            return srcVector.getComponents();
        }

        public double getAngle()
        {
            double[] c = srcVector.getComponents();
            return Math.Atan2(c[1], c[0]);
        }
    }
}