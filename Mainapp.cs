using System;

namespace QuadraticEquationsCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter coefficients for ax^2 + bx + c = 0");

            double a = ReadNonZeroDouble("\na (≠ 0): ");
            double b = ReadDouble("b: ");
            double c = ReadDouble("c: ");

            double D = b * b - 4 * a * c;
            double denom = 2 * a;

            Console.WriteLine($"\nDiscriminant: D = {D}");

            if (D > 0)
            {
                double r1 = (-b + Math.Sqrt(D)) / denom;
                double r2 = (-b - Math.Sqrt(D)) / denom;
                Console.WriteLine("============================");
                Console.WriteLine($"Equation: {a}x² + {b}x + {c} = 0");

                Console.WriteLine("\nRoot(Decimal):");
                Console.WriteLine($"  x1 = {r1:F4}");
                Console.WriteLine($"  x2 = {r2:F4}");

                Console.WriteLine("\nRoot(Formula):");
                Console.WriteLine($"  x = ( -{b} ± √{D} ) / {denom}");

                Console.WriteLine("\nRoot(Radical Symbol):");
                if (IsPerfectSquare(D))
                {
                    long s = (long)Math.Round(Math.Sqrt(D));
                    Console.WriteLine($"  x = ( -{b} ± {s} ) / {denom}");
                    Console.WriteLine("============================");
                }
                else
                {
                    var rad = SimplifyRadical((long)Math.Round(D));
                    Console.WriteLine($"  x = ( -{b} ± {rad.Coef}√{rad.Inner} ) / {denom}");
                    Console.WriteLine("============================");
                }
            }
            else if (D == 0)
            {
                double r = -b / denom;
  
                Console.WriteLine("============================");
                Console.WriteLine($"Equation: {a}x² + {b}x + {c} = 0");
                Console.WriteLine($"\nRoot(Decimal):");
                Console.WriteLine($"  x = {r:F4}");

                Console.WriteLine("\nRoot(Formula):");
                Console.WriteLine($"  x = ( -{b} ) / {denom}");

                Console.WriteLine("\nRoot(Radical Symbol):");
                Console.WriteLine($"  x = ( -{b} ) / {denom}");
                Console.WriteLine("============================");
            }
            else
            {
                double realPart = -b / denom;
                double imagPart = Math.Sqrt(-D) / denom;
                Console.WriteLine("============================");
                Console.WriteLine($"Equation: {a}x² + {b}x + {c} = 0");
                Console.WriteLine($"\nRoot(Decimal):");
                Console.WriteLine($"  x1 = {realPart:F4} + {imagPart:F4}i");
                Console.WriteLine($"  x2 = {realPart:F4} - {imagPart:F4}i");

                Console.WriteLine("\nRoot(Formula):");
                Console.WriteLine($"  x = ( -{b} ± √({D}) ) / {denom}");

                Console.WriteLine("\nRoot(Radical Symbol):");
                var rad = SimplifyRadical((long)Math.Round(-D));
                Console.WriteLine($"  x = ( -{b} ± {rad.Coef}√{rad.Inner}i ) / {denom}");
                Console.WriteLine("============================");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static double ReadDouble(string prompt)
        {
            double val;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out val))
                    return val;
                Console.WriteLine("Invalid input.");
            }
        }

        static bool IsPerfectSquare(double x)
        {
            double r = Math.Sqrt(x);
            return Math.Abs(r - Math.Round(r)) < 1e-10;
        }

        struct Radical
        {
            public long Coef;
            public long Inner;
        }

        static Radical SimplifyRadical(long n)
        {
            long maxSq = 1;
            for (long k = 2; k * k <= n; k++)
            {
                long sq = k * k;
                if (n % sq == 0 && sq > maxSq)
                    maxSq = sq;
            }
            return new Radical
            {
                Coef = (long)Math.Sqrt(maxSq),
                Inner = n / maxSq
            };
        }

        static double ReadNonZeroDouble(string prompt)
        {
            double val;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out val) && val != 0)
                    return val;
                Console.WriteLine("Invalid input. Coefficient 'a' must not be zero.");
            }
        }
    }
}