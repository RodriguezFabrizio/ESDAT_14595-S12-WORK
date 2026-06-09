using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRAFO
{
    internal class Grafo
    {
        private int[,] matriz;
        public int limite;

        public Grafo(int MaximoNumero)
        {
limite = MaximoNumero;
            matriz = new int[limite + 1, limite + 1];
        }
        public void Agregar(int n1, int n2, int valor)
        {
            matriz[n1, n2] = valor;

            matriz[n2, n1] = valor;
        }
        public void Imprimir()
        {
            for (int i = 1; i <= limite; i++)
            {
                Console.Write($"{i} --> ");
                for (int j = 1; j <= limite; j++)
                {
                    if (matriz[i,j] != 0)
                    {
                        Console.Write($" [{j},{matriz[i,j]}]");
                    }

                }
                Console.WriteLine();
            }
        }

    }
}
