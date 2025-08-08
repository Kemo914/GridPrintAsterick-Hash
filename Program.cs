using System;

namespace Exercise3
{

    class Program
    {
        static void Main(string[] args)

        {
            for(int row = 1; row <= 5; row++)
            {
                for(int Column = 1; Column <= 5; Column++)
                {
                    if(Column % 2 == 0)
                    {
                        Console.Write("#  ");
                    }
                    else
                    {
                        Console.Write("*  ");
                    }
                }
                Console.WriteLine();
            }
            
        }
    }
}