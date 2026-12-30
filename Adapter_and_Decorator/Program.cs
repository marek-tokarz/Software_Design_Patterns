using System;
using AdapterAndDecorator.Adapters;
using AdapterAndDecorator.Interfaces;
using AdapterAndDecorator.Vectors;

namespace AdapterAndDecorator
{
    public class Program
    {
        static void Main(string[] args)
        {
            Vector2D v1 = new Vector2D(3, 4);
            IVector v2 = new Vector2D(1, 2);

            double scalar_product = v1.cdot(v2);

            Console.WriteLine("Scalar product of two vectors = " + scalar_product);

            // An Adapter for an already existing vector v1
            IPolar2D polar = new Polar2DAdapter(v1);
            Console.WriteLine("Abs = " + polar.abs());
            Console.WriteLine("Angle [rad] = " + polar.getAngle());

            Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
            Console.ReadKey();
        }
    }
}