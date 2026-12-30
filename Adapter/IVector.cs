using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public interface IVector
    {
        double abs();

        double cdot(IVector v);

        double[] getComponents();
    }
}
