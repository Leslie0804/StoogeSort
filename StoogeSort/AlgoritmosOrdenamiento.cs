namespace StoogeSort
{
    /// <summary>
    /// Guarda los contadores de una ejecución de un algoritmo.
    /// </summary>
    public class Contadores
    {
        // Cuántas veces se compararon dos elementos del arreglo.
        public long Comparaciones;

        // Cuántos intercambios se hicieron.
        // En Merge Sort cuenta las escrituras en el arreglo, porque no hace intercambios.
        public long Intercambios;
    }

    /// <summary>
    /// Algoritmos de ordenamiento para el benchmark: sin animación y siempre en orden ascendente.
    /// Cada método ordena el arreglo que recibe y va sumando en "contadores".
    /// </summary>
    public static class AlgoritmosOrdenamiento
    {
        // ==========================================================
        //  STOOGE SORT  —  Θ(n^2.71)
        // ==========================================================

        public static void StoogeSort(int[] a, Contadores contadores)
        {
            if (a.Length > 0)
            {
                Stooge(a, 0, a.Length - 1, contadores);
            }
        }

        // Igual que en la pestaña Visualización, pero sin esperas ni dibujo.
        private static void Stooge(int[] a, int i, int j, Contadores contadores)
        {
            contadores.Comparaciones++;          // una comparación por llamada
            if (a[i] > a[j])
            {
                Intercambiar(a, i, j);
                contadores.Intercambios++;
            }

            int tamano = j - i + 1;
            if (tamano > 2)
            {
                int t = tamano / 3;              // división entera
                Stooge(a, i, j - t, contadores); // primeros 2/3
                Stooge(a, i + t, j, contadores); // últimos 2/3
                Stooge(a, i, j - t, contadores); // primeros 2/3 otra vez
            }
        }

        // ==========================================================
        //  BUBBLE SORT  —  O(n²)
        // ==========================================================

        public static void BubbleSort(int[] a, Contadores contadores)
        {
            int n = a.Length;
            for (int pasada = 0; pasada < n - 1; pasada++)
            {
                bool huboIntercambio = false;

                // En cada pasada, el mayor de la parte sin ordenar "sube" al final.
                for (int k = 0; k < n - 1 - pasada; k++)
                {
                    contadores.Comparaciones++;
                    if (a[k] > a[k + 1])
                    {
                        Intercambiar(a, k, k + 1);
                        contadores.Intercambios++;
                        huboIntercambio = true;
                    }
                }

                // Si en una pasada no hubo intercambios, el arreglo ya está ordenado.
                // Por eso, con datos ya ordenados (mejor caso) solo hace una pasada.
                if (!huboIntercambio)
                {
                    break;
                }
            }
        }

        // ==========================================================
        //  MERGE SORT  —  O(n log n)
        // ==========================================================

        public static void MergeSort(int[] a, Contadores contadores)
        {
            if (a.Length > 1)
            {
                int[] auxiliar = new int[a.Length]; // espacio extra para mezclar
                Merge(a, auxiliar, 0, a.Length - 1, contadores);
            }
        }

        private static void Merge(int[] a, int[] auxiliar, int inicio, int fin, Contadores contadores)
        {
            if (inicio >= fin)
            {
                return; // un solo elemento ya está ordenado
            }

            // 1) Dividir en dos mitades y ordenar cada una.
            int medio = inicio + (fin - inicio) / 2;
            Merge(a, auxiliar, inicio, medio, contadores);
            Merge(a, auxiliar, medio + 1, fin, contadores);

            // 2) Copiar el rango al arreglo auxiliar.
            for (int k = inicio; k <= fin; k++)
            {
                auxiliar[k] = a[k];
            }

            // 3) Mezclar las dos mitades ordenadas, escribiendo de vuelta en "a".
            int izq = inicio;     // recorre la mitad izquierda
            int der = medio + 1;  // recorre la mitad derecha
            int destino = inicio; // posición donde se escribe en "a"

            while (izq <= medio && der <= fin)
            {
                contadores.Comparaciones++;
                if (auxiliar[izq] <= auxiliar[der])
                {
                    a[destino] = auxiliar[izq];
                    izq++;
                }
                else
                {
                    a[destino] = auxiliar[der];
                    der++;
                }
                destino++;
                contadores.Intercambios++; // aquí cuenta escrituras en el arreglo
            }

            // Lo que sobre de la mitad izquierda se copia tal cual.
            while (izq <= medio)
            {
                a[destino] = auxiliar[izq];
                izq++;
                destino++;
                contadores.Intercambios++;
            }

            // Lo que sobre de la mitad derecha también.
            while (der <= fin)
            {
                a[destino] = auxiliar[der];
                der++;
                destino++;
                contadores.Intercambios++;
            }
        }

        // ==========================================================
        //  QUICK SORT (pivote central)  —  O(n log n) promedio, O(n²) peor caso
        // ==========================================================

        public static void QuickSort(int[] a, Contadores contadores)
        {
            if (a.Length > 1)
            {
                Quick(a, 0, a.Length - 1, contadores);
            }
        }

        private static void Quick(int[] a, int inicio, int fin, Contadores contadores)
        {
            // El pivote es el elemento del centro del rango.
            int pivote = a[inicio + (fin - inicio) / 2];
            int i = inicio;
            int j = fin;

            // Partición: a la izquierda quedan los menores o iguales al pivote
            // y a la derecha los mayores o iguales.
            while (i <= j)
            {
                // Avanzamos i mientras a[i] sea menor que el pivote.
                while (true)
                {
                    contadores.Comparaciones++;
                    if (a[i] < pivote) { i++; } else { break; }
                }

                // Retrocedemos j mientras a[j] sea mayor que el pivote.
                while (true)
                {
                    contadores.Comparaciones++;
                    if (a[j] > pivote) { j--; } else { break; }
                }

                if (i <= j)
                {
                    if (i < j)
                    {
                        Intercambiar(a, i, j);
                        contadores.Intercambios++;
                    }
                    i++;
                    j--;
                }
            }

            // Ordenamos cada parte por separado.
            if (inicio < j)
            {
                Quick(a, inicio, j, contadores);
            }
            if (i < fin)
            {
                Quick(a, i, fin, contadores);
            }
        }

        // ==========================================================
        //  AYUDANTES
        // ==========================================================

        private static void Intercambiar(int[] a, int i, int j)
        {
            int temporal = a[i];
            a[i] = a[j];
            a[j] = temporal;
        }

        /// <summary>
        /// Devuelve true si el arreglo quedó en orden ascendente.
        /// </summary>
        public static bool EstaOrdenado(int[] a)
        {
            for (int k = 1; k < a.Length; k++)
            {
                if (a[k - 1] > a[k])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
