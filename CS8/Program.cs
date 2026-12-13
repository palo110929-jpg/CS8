using System;

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Sesion 25: Introduccion a la recursividad
            // Inicializacion
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Producto: {producto}");

            //Recursividad: Cualidad de recursivo
            //Recursivo: [Algo] que se contiene a si mismo un numero indefinido de veces.
            //Funcion recursiva: Funcion unicamente que se contiene a si misma.

            //Sintaxis: Funcion recursiva
            /*
            tipo_dato_devuelto identificador_funcion (parametros)
            {
            caso base
            caso recursiva
            }
            */

            //Ejemplo 1: Funcion recursiva
            int Factorial(int n)
            {
                if (n == 0)
                {
                    return 1;
                }
                else
                {
                    return n * Factorial(n - 1);
                }
                Console.WriteLine($"Factorial: {Factorial(4)}");
            }

            // Sesión 27: Funciones recursivas
            // Diego Palomino 331-27
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso Base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }

            // Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");
            // Sesion 27: Invocaciones, devoluciones y evaluaciones
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if(a == 0 && b == 0)
                {
                    return 0;
                }
                else
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a - 1, b);
                    }
                    else
                    {
                        retunr b + FuncionS(a, b - 1);
                    }
                }
            }
            // Proyecto 
            // Diego Palomino 331-27
            int NumeroPerfecto(int n, int p)
            {
                if (n - 1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if(p % (n - 1) == 0)
                    {
                        return (n - 1) + NumeroPerfecto(n - 1, p);
                    }
                    else
                    {
                        return (n - n) + NumeroPerfecto(n - 1, p);
                    }
                }

            }
            Console.WriteLine($"Numero perfecto; {NumeroPerfecto(28 , 28)}");

          /*  
            Invocaciones                   Devoluciones                    Evaluaciones
            NumeroPerfecto(28, 28)         0 + NumeroPerfecto(27, 28)      0 + 28 = 28
            NumeroPerfecto(27, 28)         0 + NumeroPerfecto(26, 28)      0 + 28 = 28
            NumeroPerfecto(26, 28)         0 + NumeroPerfecto(25, 28)      0 + 28 = 28
            NumeroPerfecto(25, 28)         0 + NumeroPerfecto(24, 28)      0 + 28 = 28
            NumeroPerfecto(24, 28)         0 + NumeroPerfecto(23, 28)      0 + 28 = 28
            NumeroPerfecto(23, 28)         0 + NumeroPerfecto(22, 28)      0 + 28 = 28
            NumeroPerfecto(22, 28)         0 + NumeroPerfecto(21, 28)      0 + 28 = 28
            NumeroPerfecto(21, 28)         0 + NumeroPerfecto(20, 28)      0 + 28 = 28
            NumeroPerfecto(20, 28)         0 + NumeroPerfecto(19, 28)      0 + 28 = 28
            NumeroPerfecto(19, 28)         0 + NumeroPerfecto(18, 28)      0 + 28 = 28
            NumeroPerfecto(18, 28)         0 + NumeroPerfecto(17, 28)      0 + 28 = 28
            NumeroPerfecto(17, 28)         0 + NumeroPerfecto(16, 28)      0 + 28 = 28
            NumeroPerfecto(16, 28)         0 + NumeroPerfecto(15, 28)      0 + 28 = 28
            NumeroPerfecto(15, 28)         14 + NumeroPerfecto(14, 28)     14 + 14 = 28
            NumeroPerfecto(14, 28)         0 + NumeroPerfecto(13, 28)      0 + 14 = 14
            NumeroPerfecto(13, 28)         0 + NumeroPerfecto(12, 28)      0 + 14 = 14 
            NumeroPerfecto(12, 28)         0 + NumeroPerfecto(11, 28)      0 + 14 = 14
            NumeroPerfecto(11, 28)         0 + NumeroPerfecto(10, 28)      0 + 14 = 14
            NumeroPerfecto(10, 28)         0 + NumeroPerfecto(9, 28)       0 + 14 = 14
            NumeroPerfecto(9, 28)          0 + NumeroPerfecto(8, 28)       0 + 14 = 14
            NumeroPerfecto(8, 28)          7 + NumeroPerfecto(7, 28)       7 + 7 = 14
            NumeroPerfecto(7, 28)          0 + NumeroPerfecto(6, 28)       0 + 7 = 7
            NumeroPerfecto(6, 28)          0 + NumeroPerfecto(5, 28)       0 + 7 = 7
            NumeroPerfecto(5, 28)          4 + NumeroPerfecto(4, 28)       4 + 3 = 7
            NumeroPerfecto(4, 28)          0 + NumeroPerfecto(3, 28)       0 + 3 = 3
            NumeroPerfecto(3, 28)          2 + NumeroPerfecto(2, 28)       2 + 1 = 3
            NumeroPerfecto(2, 28)          1                               1
*/
        }
    }
}

