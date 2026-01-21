using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinPrueba
{
    class Operaciones
    {
        public  decimal Sumar(decimal a, decimal b)
        {
            return a + b;
        }

        public  decimal Restar(decimal a, decimal b)
        {
            return a - b;
        }

        public decimal Multiplicar(decimal a, decimal b)
        {
            return a * b;
        }

        public decimal Dividir(decimal a, decimal b)
        {
            if (b == 0)
                throw new DivideByZeroException("No se puede dividir entre cero.");

            return a / b;
        }

    }
}
