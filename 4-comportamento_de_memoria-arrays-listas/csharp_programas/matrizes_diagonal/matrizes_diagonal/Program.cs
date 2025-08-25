using System;

namespace matrizes_diagonal
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n, m;

            Console.WriteLine("Digite o valor da matriz: ");
            n = int.Parse(Console.ReadLine());

            int[,] mat = new int[n,n];

            int negativos = 0;

            for (int i = 0; i < n; i++)
            {

                string[] values = Console.ReadLine().Split(' ');

                for (int j = 0; j < n; j++)
                {
                    mat[i, j] = int.Parse(values[j]);

                    if (mat[i, j] < 0)
                    {
                        negativos++;
                    }
                }
            }

            for (int i = 0; i < n; i++)
            {
                    Console.Write(mat[i,i] + " ");
            }

            Console.WriteLine("Quantidade de negativos: " + negativos);
        } 
    }
}