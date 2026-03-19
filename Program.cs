using System;
using System.Text;

namespace ArbolBST_Kasandra
{
    // ────────────────────────────────────────────────
    // Clase Nodo
    public class Nodo
    {
        public int Valor { get; set; }
        public Nodo? Izquierdo { get; set; }
        public Nodo? Derecho { get; set; }

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    // ────────────────────────────────────────────────
    // Clase Árbol BST
    public class ArbolBST
    {
        public Nodo? Raiz { get; private set; }

        public ArbolBST()
        {
            Raiz = null;
        }

        // INSERTAR
        public void Insertar(int valor)
        {
            Raiz = InsertarRec(Raiz, valor);
        }

        private Nodo InsertarRec(Nodo? nodo, int valor)
        {
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = InsertarRec(nodo.Derecho, valor);
            // duplicados → se ignoran

            return nodo;
        }

        // BUSCAR / EXISTE
        public bool Existe(int valor)
        {
            return BuscarRec(Raiz, valor) != null;
        }

        private Nodo? BuscarRec(Nodo? nodo, int valor)
        {
            if (nodo == null || nodo.Valor == valor)
                return nodo;

            return valor < nodo.Valor
                ? BuscarRec(nodo.Izquierdo, valor)
                : BuscarRec(nodo.Derecho, valor);
        }

        // ELIMINAR
        public void Eliminar(int valor)
        {
            Raiz = EliminarRec(Raiz, valor);
        }

        private Nodo? EliminarRec(Nodo? nodo, int valor)
        {
            if (nodo == null) return null;

            if (valor < nodo.Valor)
                nodo.Izquierdo = EliminarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = EliminarRec(nodo.Derecho, valor);
            else
            {
                // 0 hijos
                if (nodo.Izquierdo == null && nodo.Derecho == null)
                    return null;

                // 1 hijo
                if (nodo.Izquierdo == null) return nodo.Derecho;
                if (nodo.Derecho == null) return nodo.Izquierdo;

                // 2 hijos → sucesor (mínimo subárbol derecho)
                Nodo sucesor = MinimoNodo(nodo.Derecho);
                nodo.Valor = sucesor.Valor;
                nodo.Derecho = EliminarRec(nodo.Derecho, sucesor.Valor);
            }
            return nodo;
        }

        private Nodo MinimoNodo(Nodo nodo)
        {
            Nodo actual = nodo;
            while (actual.Izquierdo != null)
                actual = actual.Izquierdo;
            return actual;
        }

        // MÍNIMO - MÁXIMO
        public int? Minimo() => Raiz == null ? null : MinimoNodo(Raiz).Valor;

        public int? Maximo()
        {
            if (Raiz == null) return null;
            Nodo actual = Raiz;
            while (actual.Derecho != null)
                actual = actual.Derecho;
            return actual.Valor;
        }

        // ALTURA (raíz = 0)
        public int Altura() => CalcularAltura(Raiz);

        private int CalcularAltura(Nodo? nodo)
        {
            if (nodo == null) return -1;
            return 1 + Math.Max(CalcularAltura(nodo.Izquierdo), CalcularAltura(nodo.Derecho));
        }

        // RECORRIDOS
        public void Preorden() { Console.Write("Preorden : "); RecPre(Raiz); Console.WriteLine(); }
        public void Inorden() { Console.Write("Inorden  : "); RecIn(Raiz); Console.WriteLine(); }
        public void Postorden() { Console.Write("Postorden: "); RecPost(Raiz); Console.WriteLine(); }

        private void RecPre(Nodo? n)
        {
            if (n == null) return;
            Console.Write(n.Valor + " ");
            RecPre(n.Izquierdo);
            RecPre(n.Derecho);
        }

        private void RecIn(Nodo? n)
        {
            if (n == null) return;
            RecIn(n.Izquierdo);
            Console.Write(n.Valor + " ");
            RecIn(n.Derecho);
        }

        private void RecPost(Nodo? n)
        {
            if (n == null) return;
            RecPost(n.Izquierdo);
            RecPost(n.Derecho);
            Console.Write(n.Valor + " ");
        }

        // LIMPIAR
        public void Limpiar() => Raiz = null;

        // Visualización simple (para capturas)
        public void ImprimirArbol()
        {
            if (Raiz == null)
            {
                Console.WriteLine("Árbol vacío");
                return;
            }
            Console.WriteLine("Estructura del árbol:");
            ImprimirRec(Raiz, "", true);
        }

        private void ImprimirRec(Nodo? nodo, string prefijo, bool esUltimo)
        {
            if (nodo == null) return;

            Console.Write(prefijo);
            if (esUltimo)
            {
                Console.Write("└── ");
                prefijo += "    ";
            }
            else
            {
                Console.Write("├── ");
                prefijo += "│   ";
            }

            Console.WriteLine(nodo.Valor);

            ImprimirRec(nodo.Izquierdo, prefijo, false);
            ImprimirRec(nodo.Derecho, prefijo, true);
        }
    }

    // ────────────────────────────────────────────────
    // Programa principal
    internal class Program
    {
        static void Main(string[] args)
        {
            // Configuración para que se vean bien los acentos, ñ, ¿, ¡ en la consola
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ArbolBST arbol = new ArbolBST();
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("═══════════════════════════════════════════════");
                Console.WriteLine("       ÁRBOL BINARIO DE BÚSQUEDA - BST         ");
                Console.WriteLine("═══════════════════════════════════════════════");
                Console.ResetColor();

                Console.WriteLine(" 1. Insertar valor");
                Console.WriteLine(" 2. Buscar valor");
                Console.WriteLine(" 3. Eliminar valor");
                Console.WriteLine(" 4. Mostrar recorridos (Pre/In/Post)");
                Console.WriteLine(" 5. Mostrar mínimo, máximo y altura");
                Console.WriteLine(" 6. Limpiar el árbol");
                Console.WriteLine(" 7. Ver estructura del árbol");
                Console.WriteLine(" 0. Salir");
                Console.Write("\n→ Opción: ");

                if (!int.TryParse(Console.ReadLine(), out int opcion))
                    opcion = -1;

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Valor a insertar: ");
                        if (int.TryParse(Console.ReadLine(), out int val))
                        {
                            arbol.Insertar(val);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"→ {val} insertado");
                            Console.ResetColor();
                        }
                        else Console.WriteLine("Valor inválido");
                        break;

                    case 2:
                        Console.Write("Valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int busca))
                        {
                            bool existe = arbol.Existe(busca);
                            Console.WriteLine(existe
                                ? $"→ {busca} SÍ existe"
                                : $"→ {busca} NO existe");
                        }
                        else Console.WriteLine("Valor inválido");
                        break;

                    case 3:
                        Console.Write("Valor a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int elim))
                        {
                            arbol.Eliminar(elim);
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"→ Intentado eliminar {elim}");
                            Console.ResetColor();
                        }
                        else Console.WriteLine("Valor inválido");
                        break;

                    case 4:
                        if (arbol.Raiz == null)
                            Console.WriteLine("Árbol vacío");
                        else
                        {
                            arbol.Preorden();
                            arbol.Inorden();
                            arbol.Postorden();
                        }
                        break;

                    case 5:
                        if (arbol.Raiz == null)
                            Console.WriteLine("Árbol vacío");
                        else
                        {
                            Console.WriteLine($"Mínimo : {arbol.Minimo()}");
                            Console.WriteLine($"Máximo : {arbol.Maximo()}");
                            Console.WriteLine($"Altura : {arbol.Altura()} (raíz = 0)");
                        }
                        break;

                    case 6:
                        arbol.Limpiar();
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Árbol limpiado completamente");
                        Console.ResetColor();
                        break;

                    case 7:
                        arbol.ImprimirArbol();
                        break;

                    case 0:
                        salir = true;
                        Console.WriteLine("\n¡Hasta luego!");
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opción no válida");
                        Console.ResetColor();
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey(true);
                }
            }
        }
    }
}
