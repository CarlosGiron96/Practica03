using System;

namespace ArbolBinarioBusqueda
{
    class Nodo
    {
        public int Valor;
        public Nodo Izquierdo, Derecho;
        public Nodo(int valor) { Valor = valor; Izquierdo = Derecho = null; }
    }

    class BST
    {
        public Nodo Raiz;

        // --- Métodos de Gestión (Insertar, Buscar, Eliminar) ---
        public void Insertar(int valor) => Raiz = InsertarRec(Raiz, valor);
        private Nodo InsertarRec(Nodo raiz, int valor) {
            if (raiz == null) return new Nodo(valor);
            if (valor < raiz.Valor) raiz.Izquierdo = InsertarRec(raiz.Izquierdo, valor);
            else if (valor > raiz.Valor) raiz.Derecho = InsertarRec(raiz.Derecho, valor);
            return raiz;
        }

        public void Eliminar(int valor) => Raiz = EliminarRec(Raiz, valor);
        private Nodo EliminarRec(Nodo raiz, int valor) {
            if (raiz == null) return null;
            if (valor < raiz.Valor) raiz.Izquierdo = EliminarRec(raiz.Izquierdo, valor);
            else if (valor > raiz.Valor) raiz.Derecho = EliminarRec(raiz.Derecho, valor);
            else {
                if (raiz.Izquierdo == null) return raiz.Derecho;
                if (raiz.Derecho == null) return raiz.Izquierdo;
                raiz.Valor = ValorMinimo(raiz.Derecho);
                raiz.Derecho = EliminarRec(raiz.Derecho, raiz.Valor);
            }
            return raiz;
        }

        public bool Buscar(int valor) => BuscarRec(Raiz, valor);
        private bool BuscarRec(Nodo raiz, int valor) {
            if (raiz == null) return false;
            if (raiz.Valor == valor) return true;
            return valor < raiz.Valor ? BuscarRec(raiz.Izquierdo, valor) : BuscarRec(raiz.Derecho, valor);
        }

        // --- NUEVO: Visualización Gráfica en Consola ---
        public void Visualizar()
        {
            if (Raiz == null) Console.WriteLine("El árbol está vacío.");
            else VisualizarRec(Raiz, 0);
        }

        private void VisualizarRec(Nodo nodo, int nivel)
        {
            if (nodo == null) return;

            // Primero procesamos el lado derecho (quedará arriba en la consola)
            VisualizarRec(nodo.Derecho, nivel + 1);

            // Imprimimos el nodo actual con sangría proporcional al nivel
            Console.WriteLine(new string(' ', nivel * 6) + "──> " + nodo.Valor);

            // Luego el lado izquierdo (quedará abajo)
            VisualizarRec(nodo.Izquierdo, nivel + 1);
        }

        // --- Utilidades ---
        public int ValorMinimo(Nodo r) { int m = r.Valor; while (r.Izquierdo != null) { m = r.Izquierdo.Valor; r = r.Izquierdo; } return m; }
        public int ValorMaximo(Nodo r) { int m = r.Valor; while (r.Derecho != null) { m = r.Derecho.Valor; r = r.Derecho; } return m; }
        public int Altura(Nodo n) => n == null ? 0 : 1 + Math.Max(Altura(n.Izquierdo), Altura(n.Derecho));

        // --- Recorridos ---
        public void Inorden(Nodo r) { if (r != null) { Inorden(r.Izquierdo); Console.Write(r.Valor + " "); Inorden(r.Derecho); } }
        public void Preorden(Nodo r) { if (r != null) { Console.Write(r.Valor + " "); Preorden(r.Izquierdo); Preorden(r.Derecho); } }
        public void Postorden(Nodo r) { if (r != null) { Postorden(r.Izquierdo); Postorden(r.Derecho); Console.Write(r.Valor + " "); } }
    }

    class Program
    {
        static void Main()
        {
            BST arbol = new BST();
            int opcion, valor;

            do
            {
                Console.WriteLine("\n======================================");
                Console.WriteLine("    ÁRBOL BINARIO DE BÚSQUEDA (BST)");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Insertar      2. Buscar      3. Eliminar");
                Console.WriteLine("4. Recorridos    5. Estadísticas 6. VISUALIZAR");
                Console.WriteLine("7. Limpiar       0. Salir");
                Console.Write("\nSeleccione una opción: ");
                
                if (!int.TryParse(Console.ReadLine(), out opcion)) continue;

                switch (opcion)
                {
                    case 1:
                        Console.Write("Valor: ");
                        if (int.TryParse(Console.ReadLine(), out valor)) arbol.Insertar(valor);
                        break;
                    case 2:
                        Console.Write("Buscar valor: ");
                        if (int.TryParse(Console.ReadLine(), out valor))
                            Console.WriteLine(arbol.Buscar(valor) ? "¡Encontrado!" : "No se encuentra.");
                        break;
                    case 3:
                        Console.Write("Eliminar valor: ");
                        if (int.TryParse(Console.ReadLine(), out valor)) arbol.Eliminar(valor);
                        break;
                    case 4:
                        Console.WriteLine("\n[INORDEN]: "); arbol.Inorden(arbol.Raiz);
                        Console.WriteLine("\n[PREORDEN]: "); arbol.Preorden(arbol.Raiz);
                        Console.WriteLine("\n[POSTORDEN]: "); arbol.Postorden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 5:
                        if (arbol.Raiz == null) Console.WriteLine("Árbol vacío.");
                        else {
                            Console.WriteLine($"Mínimo: {arbol.ValorMinimo(arbol.Raiz)}");
                            Console.WriteLine($"Máximo: {arbol.ValorMaximo(arbol.Raiz)}");
                            Console.WriteLine($"Altura: {arbol.Altura(arbol.Raiz)}");
                        }
                        break;
                    case 6:
                        Console.WriteLine("\nESTRUCTURA DEL ÁRBOL (Rotado 90°):\n");
                        arbol.Visualizar();
                        break;
                    case 7:
                        arbol.Raiz = null;
                        Console.WriteLine("Árbol reiniciado.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
