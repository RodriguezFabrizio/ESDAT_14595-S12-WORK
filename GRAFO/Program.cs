using System;
using GRAFO;
Grafo g = new Grafo(3);

g.Agregar(1, 2, 10);
g.Agregar(1, 3, 20);
g.Agregar(2, 3, 50);

g.Imprimir();