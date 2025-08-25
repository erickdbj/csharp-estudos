using System;
using System.Threading.Channels;

namespace exercicio_fixacao
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int m, n;

            Console.WriteLine("Digite o número de linhas da sua matriz: ");
            n = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o número de colunas da sua matriz: ");
            m = int.Parse(Console.ReadLine());

            int[,] mat = new int[n, m];

            for(int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++) 
                { 
                    mat[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine();

            for  (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(mat[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            int x = int.Parse(Console.ReadLine());
            int left, right, down, up;

            Console.WriteLine();
            
            for(int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (x == mat[i, j])
                    {
                        Console.WriteLine("Position " + i + ", " + j + ": ");

                        Console.WriteLine();

                        if (j > 0)
                        {
                            left = mat[i, j-1];
                            Console.WriteLine("Left: " + left);
                        }
                        else
                        {
                            Console.WriteLine("Esquerda nada.");
                        }

                        if (j < m-1)
                        {
                            right = mat[i, j+1];
                            Console.WriteLine("Right: " + right);
                        }
                        else
                        {
                            Console.WriteLine("Direita nada.");
                        }

                        if (i > 0)
                        {
                            up = mat[i-1, j];
                            Console.WriteLine("Up: " + up);
                        }
                        else
                        {
                            Console.WriteLine("Emcima nada.");
                        }

                        if (i < n - 1)
                        {
                            down = mat[i+1, j];
                            Console.WriteLine("Down: " + down); 
                        }
                        else
                        {
                            Console.WriteLine("Embaixo nada.");
                        }

                        Console.WriteLine();
                    }
                }
            }

        }
    }
}