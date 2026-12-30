using System;

namespace Adapter
{
    public class Program
    {
        static void Main(string[] args)
        {
            IVector v1 = new Vector2D(3, 4);
            IVector v2 = new Vector2D(1, 2);

            double scalar_product = v1.cdot(v2);

            Console.WriteLine("Scalar product = " + scalar_product);

            Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
            Console.ReadKey();
        }
    }
}