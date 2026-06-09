using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRAFO
{
    internal class Enlace
    {
        public Enlace(int nodo, int valor)
        {
            Nodo = nodo;
            Valor = valor;
        }

        public int Nodo {  get; set; }
        public int Valor { get; set; }

    }
}
