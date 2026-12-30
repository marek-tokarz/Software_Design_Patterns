using System;
using System.Collections.Generic;
using System.Text;

namespace AdapterAndDecorator
{
    public interface IVector
    {
        double abs();

        double cdot(IVector v);

        double[] getComponents();
    }
}
