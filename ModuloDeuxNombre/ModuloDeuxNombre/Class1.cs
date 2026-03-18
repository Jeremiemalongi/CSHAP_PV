using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuloDeuxNombre
{
    public class Class1
    {
        public int modulo(int n1, int n2)
        {
            if (n2 == 0)
            {
                throw new DivideByZeroException("Division par Zero impossible");
            }
            return n1 % n2;
        }
    }
}
