using System;
using AdapterAndDecorator.Adapters;
using AdapterAndDecorator.Decorators;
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

            // A Decorator for an already existing vector v1
            Vector3DDecorator d = new Vector3DDecorator(v1, 0);   // v1 = (3, 4)
            Vector3DDecorator result = d.cross(v2);               // v2 = (1, 2)

            Console.WriteLine("Cross = " + string.Join("; ", result.getComponents()));   // 0; 0; 2

            // Another Decorator for an already existing vector v1
            Vector3DDecorator d2 = new Vector3DDecorator(v1, 5);   // (3, 4, 5)
            Console.WriteLine("Cross = " + string.Join("; ", d2.cross(v2).getComponents()));   // -10; 5; 2

            // 3D Vector using Inheritance
            Console.WriteLine("--- Vector3DInheritance ---");
            Vector3DInheritance inh = new Vector3DInheritance(3, 4, 12);

            Console.WriteLine("Components = " + string.Join("; ", inh.getComponents()));
            Console.WriteLine("Abs = " + inh.abs());
            Console.WriteLine("Dot = " + inh.cdot(v2));
            Console.WriteLine("Cross = " + string.Join("; ", inh.cross(v2).getComponents()));
            Console.WriteLine("Source = " + string.Join("; ", inh.getSrcV().getComponents()));

            Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
            Console.ReadKey();
        }
    }
}