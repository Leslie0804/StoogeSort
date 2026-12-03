using System.Diagnostics;

namespace StoogeSort
{
    public partial class Form1 : Form
    {
        // ==========================================================
        //  COLORES DE LAS BARRAS (los mismos que muestra la leyenda)
        // ==========================================================
        private readonly Color colorNormal = Color.SteelBlue;            // barra normal
        private readonly Color colorComparando = Color.Orange;           // A[i] y A[j] que se comparan
        private readonly Color colorIntercambio = Color.Crimson;         // barras recién intercambiadas
        private readonly Color colorRango = Color.FromArgb(220, 228, 240); // fondo del rango activo [i..j]
        private readonly Color colorOrdenado = Color.MediumSeaGreen;     // todas al terminar

        // Valor máximo permitido. Sirve para calcular la altura de las barras.
        private const int ValorMaximo = 100;

        // Los 20 datos que se cargan al abrir el programa.
        private static readonly int[] DatosPreestablecidos =
            { 42, 17, 85, 3, 64, 29, 91, 8, 56, 73, 12, 38, 97, 25, 60, 5, 81, 47, 19, 70 };

        // ==========================================================
        //  DATOS Y ESTADO DEL ORDENAMIENTO
        // ==========================================================
        private int[] datos;                       // el arreglo que se ordena y se dibuja
        private readonly Random azar = new Random();

        // Contadores (se usan "long" porque pueden crecer mucho).
        private long comparaciones;
        private long intercambios;
        private long llamadas;
        private int profundidadActual = -1;        // -1 significa "todavía no hay llamada"

        // Índices que se resaltan en el dibujo (-1 = ninguno).
        private int rangoInicio = -1, rangoFin = -1;     // rango [i..j] de la llamada actual
        private int comparandoA = -1, comparandoB = -1;  // barras que se comparan
        private int intercambioA = -1, intercambioB = -1; // barras recién intercambiadas

        private bool terminado;          // true cuando el arreglo ya quedó ordenado
        private bool ordenando;          // true mientras corre la animación
        private bool cerrarAlTerminar;   // true si el usuario cerró la ventana mientras ordenaba
        private bool cambiandoCantidadPorCodigo; // evita que nudElementos genere datos al azar
        private string estado = "Listo";

        // Permite cancelar la animación (botón Detener o cerrar la ventana).
        private CancellationTokenSource? cts;

        // ==========================================================
        //  RELOJES (Stopwatch) PARA EL TIEMPO Y LA VELOCIDAD
        // ==========================================================
        private readonly Stopwatch cronometro = new Stopwatch();     // tiempo transcurrido que se muestra
        private readonly Stopwatch relojVelocidad = new Stopwatch(); // tiempo real desde que cambió la velocidad
        private readonly Stopwatch relojDibujo = new Stopwatch();    // tiempo desde el último redibujado
        private double tiempoIdealMs; // tiempo que "debería" haber pasado según la velocidad elegida

        public Form1()
        {
            InitializeComponent();

            // Cargamos una copia de los datos preestablecidos.
            datos = (int[])DatosPreestablecidos.Clone();

            // La leyenda usa exactamente los mismos colores que el dibujo.
            lblColorNormal.BackColor = colorNormal;
            lblColorComparando.BackColor = colorComparando;
            lblColorIntercambio.BackColor = colorIntercambio;
            lblColorRango.BackColor = colorRango;
            lblColorOrdenado.BackColor = colorOrdenado;

            ActualizarEtiquetaVelocidad();
            ReiniciarContadores();

            // Benchmark: por defecto se marcan los tamaños del 10 al 500
            // (posiciones 0 a 5 de la lista; la 6 es 1000).
            for (int k = 0; k <= 5; k++)
            {
                clbTamanos.SetItemChecked(k, true);
            }
        }

        // ==========================================================
        //  ALGORITMO STOOGE SORT ANIMADO
        // ==========================================================

        /// <summary>
        /// Stooge Sort recursivo, exactamente como en la especificación.
        /// Es "async" para poder esperar entre pasos sin congelar la ventana.
        /// </summary>
        /// <param name="i">Índice inicial del rango.</param>
        /// <param name="j">Índice final del rango.</param>
        /// <param name="profundidad">Nivel de recursión (la llamada inicial es 0).</param>
        /// <param name="ascendente">true = de menor a mayor; false = de mayor a menor.</param>
        /// <param name="token">Sirve para detener el algoritmo.</param>
        private async Task StoogeSortAnimadoAsync(int i, int j, int profundidad, bool ascendente, CancellationToken token)
        {
            // Cada vez que entramos aquí es una llamada nueva.
            llamadas++;
            profundidadActual = profundidad;
            rangoInicio = i;
            rangoFin = j;

            // PASO 1: comparar A[i] con A[j] (una comparación por llamada).
            comparaciones++;
            comparandoA = i;
            comparandoB = j;
            intercambioA = -1;
            intercambioB = -1;
            await EsperarPasoAsync(token);

            // Ascendente: se intercambia si A[i] > A[j].
            // Descendente: se intercambia si A[i] < A[j].
            bool hayQueIntercambiar = ascendente ? datos[i] > datos[j] : datos[i] < datos[j];

            if (hayQueIntercambiar)
            {
                // PASO 2 (solo si hace falta): intercambiar A[i] y A[j].
                int temporal = datos[i];
                datos[i] = datos[j];
                datos[j] = temporal;
                intercambios++;

                comparandoA = -1;
                comparandoB = -1;
                intercambioA = i;
                intercambioB = j;
                await EsperarPasoAsync(token);
            }

            // Si el rango tiene más de 2 elementos, se divide en tercios.
            int tamano = j - i + 1;
            if (tamano > 2)
            {
                int t = tamano / 3; // división entera: redondea hacia abajo

                await StoogeSortAnimadoAsync(i, j - t, profundidad + 1, ascendente, token); // primeros 2/3
                await StoogeSortAnimadoAsync(i + t, j, profundidad + 1, ascendente, token); // últimos 2/3
                await StoogeSortAnimadoAsync(i, j - t, profundidad + 1, ascendente, token); // primeros 2/3 otra vez
            }
        }

        /// <summary>
        /// Espera lo que indica el deslizador de velocidad, sin congelar la ventana.
        ///
        /// Idea: llevamos la cuenta del "tiempo ideal" (pasos × milisegundos por paso)
        /// y lo comparamos con el tiempo real medido con Stopwatch.
        ///  - Si vamos adelantados, dibujamos y esperamos lo que falta (Task.Delay).
        ///  - Si vamos atrasados (por ejemplo, con velocidad 0, o porque Task.Delay
        ///    en Windows tarda como mínimo unos 15 ms), seguimos ejecutando pasos sin
        ///    esperar y solo redibujamos unas 60 veces por segundo.
        /// </summary>
        private async Task EsperarPasoAsync(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            // Se lee la velocidad en cada paso: así un cambio se aplica de inmediato.
            tiempoIdealMs += trkVelocidad.Value;
            double adelanto = tiempoIdealMs - relojVelocidad.Elapsed.TotalMilliseconds;

            if (adelanto > 0)
            {
                // Vamos adelantados: mostramos este paso y esperamos.
                Redibujar();

                // Esperamos en trozos pequeños (máx. 20 ms) para reaccionar rápido
                // si el usuario mueve el deslizador o presiona "Detener".
                while (adelanto > 0)
                {
                    await Task.Delay((int)Math.Ceiling(Math.Min(adelanto, 20)), token);
                    adelanto = tiempoIdealMs - relojVelocidad.Elapsed.TotalMilliseconds;
                }
                relojDibujo.Restart();
            }
            else if (relojDibujo.ElapsedMilliseconds >= 16)
            {
                // Vamos atrasados: ya pasaron unos 16 ms sin dibujar (≈ 60 cuadros por segundo).
                // Dibujamos y cedemos el control un momento para que la ventana responda.
                Redibujar();
                await Task.Delay(1, token);
                relojDibujo.Restart();
            }
            // Si no, seguimos con el siguiente paso sin dibujar (se agrupan pasos).
        }

        // ==========================================================
        //  BOTONES INICIAR Y DETENER
        // ==========================================================

        private async void btnIniciar_Click(object? sender, EventArgs e)
        {
            // Se reinician los contadores y se ordena desde el estado actual de los datos.
            ReiniciarContadores();
            estado = "Ordenando…";
            CambiarModoOrdenando(true);

            bool ascendente = rdbAscendente.Checked;
            cts = new CancellationTokenSource();

            // Arrancamos los relojes.
            cronometro.Restart();
            relojVelocidad.Restart();
            relojDibujo.Restart();
            tiempoIdealMs = 0;

            try
            {
                await StoogeSortAnimadoAsync(0, datos.Length - 1, 0, ascendente, cts.Token);

                // Terminó sin que lo detuvieran.
                cronometro.Stop();
                terminado = true;
                estado = "Terminado";
            }
            catch (OperationCanceledException)
            {
                // Se presionó "Detener" (o se cerró la ventana).
                // Los datos y los contadores se quedan como estaban.
                cronometro.Stop();
                estado = "Detenido";
            }
            finally
            {
                cts.Dispose();
                cts = null;

                // Quitamos los resaltados de comparación e intercambio.
                comparandoA = comparandoB = -1;
                intercambioA = intercambioB = -1;

                CambiarModoOrdenando(false);

                if (cerrarAlTerminar)
                {
                    Close(); // el usuario había pedido cerrar la ventana
                }
                else
                {
                    Redibujar();
                }
            }
        }

        private void btnDetener_Click(object? sender, EventArgs e)
        {
            // Pide la cancelación; el algoritmo se detiene en su siguiente paso.
            cts?.Cancel();
        }

        /// <summary>
        /// Activa o desactiva los controles según si se está ordenando.
        /// La velocidad y "Mostrar pesos" siempre siguen disponibles.
        /// </summary>
        private void CambiarModoOrdenando(bool activo)
        {
            ordenando = activo;
            nudElementos.Enabled = !activo;
            btnRandomizarPesos.Enabled = !activo;
            btnRandomizarPosiciones.Enabled = !activo;
            rdbAscendente.Enabled = !activo;
            rdbDescendente.Enabled = !activo;
            txtDatos.Enabled = !activo;
            btnCargarDatos.Enabled = !activo;
            btnIniciar.Enabled = !activo;
            btnDetener.Enabled = activo;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Si se está ordenando o corriendo el benchmark, no cerramos todavía:
            // primero cancelamos y la ventana se cierra cuando la tarea termina
            // (ver los bloques "finally" de btnIniciar_Click y btnEjecutarBenchmark_Click).
            if (ordenando || ejecutandoBenchmark)
            {
                e.Cancel = true;
                cerrarAlTerminar = true;
                cts?.Cancel();
                ctsBenchmark?.Cancel();
            }
        }

        // ==========================================================
        //  OPCIONES
        // ==========================================================

        private void trkVelocidad_ValueChanged(object? sender, EventArgs e)
        {
            ActualizarEtiquetaVelocidad();

            // Volvemos a empezar la cuenta del tiempo ideal con la nueva velocidad,
            // para que el cambio se note de inmediato.
            tiempoIdealMs = 0;
            relojVelocidad.Restart();
        }

        private void ActualizarEtiquetaVelocidad()
        {
            lblVelocidad.Text = $"Velocidad: {trkVelocidad.Value} ms por paso";
        }

        private void nudElementos_ValueChanged(object? sender, EventArgs e)
        {
            // Si el cambio lo hizo el programa (al cargar datos propios), no generamos datos.
            if (cambiandoCantidadPorCodigo)
            {
                return;
            }
            GenerarValoresAleatorios((int)nudElementos.Value);
        }

        private void chkMostrarPesos_CheckedChanged(object? sender, EventArgs e)
        {
            // Solo cambia lo que se dibuja; los datos no cambian.
            picBarras.Invalidate();
        }

        // ==========================================================
        //  BOTONES QUE CAMBIAN LOS DATOS
        // ==========================================================

        private void btnRandomizarPesos_Click(object? sender, EventArgs e)
        {
            GenerarValoresAleatorios(datos.Length);
        }

        private void btnRandomizarPosiciones_Click(object? sender, EventArgs e)
        {
            // Algoritmo Fisher-Yates: recorre el arreglo de atrás hacia adelante
            // e intercambia cada elemento con uno al azar de los que quedan antes (o él mismo).
            for (int k = datos.Length - 1; k > 0; k--)
            {
                int r = azar.Next(k + 1); // número al azar entre 0 y k
                int temporal = datos[k];
                datos[k] = datos[r];
                datos[r] = temporal;
            }
            ReiniciarContadores();
        }

        private void btnCargarDatos_Click(object? sender, EventArgs e)
        {
            // Separamos el texto por comas, espacios o punto y coma.
            string[] partes = txtDatos.Text.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> valores = new List<int>();

            foreach (string parte in partes)
            {
                if (!int.TryParse(parte, out int valor) || valor < 1 || valor > ValorMaximo)
                {
                    MessageBox.Show($"El valor \"{parte}\" no es válido. Escribe números enteros entre 1 y {ValorMaximo}.",
                        "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                valores.Add(valor);
            }

            if (valores.Count < (int)nudElementos.Minimum || valores.Count > (int)nudElementos.Maximum)
            {
                MessageBox.Show($"Escribe entre {nudElementos.Minimum} y {nudElementos.Maximum} valores. Escribiste {valores.Count}.",
                    "Datos no válidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            datos = valores.ToArray();

            // Ajustamos el número de elementos sin que se generen datos al azar.
            cambiandoCantidadPorCodigo = true;
            nudElementos.Value = datos.Length;
            cambiandoCantidadPorCodigo = false;

            ReiniciarContadores();
        }

        /// <summary>
        /// Crea un arreglo nuevo con valores al azar entre 1 y 100 (se permiten repetidos).
        /// </summary>
        private void GenerarValoresAleatorios(int cantidad)
        {
            datos = new int[cantidad];
            for (int k = 0; k < cantidad; k++)
            {
                datos[k] = azar.Next(1, ValorMaximo + 1); // Next(1, 101) da de 1 a 100
            }
            ReiniciarContadores();
        }

        /// <summary>
        /// Pone los contadores en cero, quita los resaltados y redibuja.
        /// </summary>
        private void ReiniciarContadores()
        {
            comparaciones = 0;
            intercambios = 0;
            llamadas = 0;
            profundidadActual = -1;
            rangoInicio = rangoFin = -1;
            comparandoA = comparandoB = -1;
            intercambioA = intercambioB = -1;
            terminado = false;
            estado = "Listo";
            cronometro.Reset();
            Redibujar();
        }

        // ==========================================================
        //  ESTADÍSTICAS Y DIBUJO
        // ==========================================================

        /// <summary>
        /// Actualiza las etiquetas y dibuja las barras en este momento.
        /// </summary>
        private void Redibujar()
        {
            ActualizarEstadisticas();
            picBarras.Refresh(); // dibuja de inmediato (llama a picBarras_Paint)
        }

        private void ActualizarEstadisticas()
        {
            lblNumDatos.Text = $"Número de datos: {datos.Length}";
            lblIntercambios.Text = $"Intercambios (saltos): {intercambios:N0}";
            lblComparaciones.Text = $"Comparaciones: {comparaciones:N0}";
            lblLlamadas.Text = $"Llamadas recursivas: {llamadas:N0}";
            lblRango.Text = rangoInicio >= 0 ? $"Rango actual: [{rangoInicio}..{rangoFin}]" : "Rango actual: —";
            lblProfundidad.Text = profundidadActual >= 0 ? $"Profundidad actual: {profundidadActual}" : "Profundidad actual: —";
            lblTiempo.Text = $"Tiempo transcurrido: {cronometro.Elapsed:mm\\:ss\\.fff}";
            lblEstado.Text = $"Estado: {estado}";
        }

        private void picBarras_Resize(object? sender, EventArgs e)
        {
            // Al cambiar el tamaño de la ventana, se vuelve a dibujar todo.
            picBarras.Invalidate();
        }

        /// <summary>
        /// Dibuja las barras con GDI+. El PictureBox ya usa doble búfer, así que no parpadea.
        /// </summary>
        private void picBarras_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(picBarras.BackColor);

            int n = datos.Length;
            if (n == 0)
            {
                return;
            }

            // Medidas del área de dibujo.
            const int margen = 10;        // espacio en los bordes
            const int espacioTexto = 20;  // espacio arriba para los números de las barras más altas
            float anchoArea = picBarras.ClientSize.Width - 2 * margen;
            float altoArea = picBarras.ClientSize.Height - 2 * margen - espacioTexto;
            if (anchoArea <= 0 || altoArea <= 0)
            {
                return; // la ventana es demasiado pequeña
            }

            float anchoCelda = anchoArea / n;                     // espacio para cada barra
            float separacion = Math.Min(4f, anchoCelda * 0.2f);   // hueco entre barras
            float anchoBarra = anchoCelda - separacion;
            float baseY = margen + espacioTexto + altoArea;       // línea donde se apoyan las barras

            // 1) Fondo sombreado del rango activo [i..j].
            if (!terminado && rangoInicio >= 0)
            {
                using SolidBrush pincelRango = new SolidBrush(colorRango);
                float x = margen + rangoInicio * anchoCelda;
                float ancho = (rangoFin - rangoInicio + 1) * anchoCelda;
                g.FillRectangle(pincelRango, x, margen, ancho, baseY - margen);
            }

            using Font fuenteNormal = new Font("Segoe UI", 9f);
            using Font fuenteChica = new Font("Segoe UI", 7f);
            using StringFormat formatoVertical = new StringFormat(StringFormatFlags.DirectionVertical);

            // 2) Las barras.
            for (int k = 0; k < n; k++)
            {
                // Elegimos el color de la barra.
                Color color = colorNormal;
                if (terminado)
                {
                    color = colorOrdenado;
                }
                else if (k == intercambioA || k == intercambioB)
                {
                    color = colorIntercambio;
                }
                else if (k == comparandoA || k == comparandoB)
                {
                    color = colorComparando;
                }

                // Altura proporcional al valor (el valor máximo es 100).
                float alto = (float)datos[k] / ValorMaximo * altoArea;
                float xBarra = margen + k * anchoCelda + separacion / 2;
                float yBarra = baseY - alto;

                using (SolidBrush pincel = new SolidBrush(color))
                {
                    g.FillRectangle(pincel, xBarra, yBarra, anchoBarra, alto);
                }

                // 3) El peso (valor) de la barra, si está activado.
                if (chkMostrarPesos.Checked)
                {
                    DibujarPeso(g, datos[k].ToString(), xBarra, yBarra, anchoBarra, alto,
                        fuenteNormal, fuenteChica, formatoVertical);
                }
            }
        }

        /// <summary>
        /// Escribe el valor de una barra. Si cabe en horizontal, va encima de la barra;
        /// si no, se escribe en vertical con letra más pequeña.
        /// </summary>
        private static void DibujarPeso(Graphics g, string texto, float xBarra, float yBarra, float anchoBarra, float alto,
            Font fuenteNormal, Font fuenteChica, StringFormat formatoVertical)
        {
            SizeF tamano = g.MeasureString(texto, fuenteNormal);

            if (tamano.Width <= anchoBarra + 2)
            {
                // Cabe en horizontal: centrado justo encima de la barra.
                float x = xBarra + (anchoBarra - tamano.Width) / 2;
                g.DrawString(texto, fuenteNormal, Brushes.Black, x, yBarra - tamano.Height);
            }
            else
            {
                // No cabe: lo escribimos en vertical con letra más pequeña.
                SizeF tamanoVertical = g.MeasureString(texto, fuenteChica, PointF.Empty, formatoVertical);
                float x = xBarra + (anchoBarra - tamanoVertical.Width) / 2;

                if (alto >= tamanoVertical.Height + 4)
                {
                    // Dentro de la barra, en la parte de arriba, en blanco.
                    g.DrawString(texto, fuenteChica, Brushes.White, x, yBarra + 2, formatoVertical);
                }
                else
                {
                    // La barra es muy baja: encima de ella, en negro.
                    g.DrawString(texto, fuenteChica, Brushes.Black, x, yBarra - tamanoVertical.Height, formatoVertical);
                }
            }
        }

        // ==========================================================
        //  PESTAÑA BENCHMARK
        // ==========================================================

        /// <summary>
        /// Describe un algoritmo del benchmark: su nombre, el método que ordena,
        /// su complejidad teórica y si cuenta escrituras (Merge Sort) en vez de intercambios.
        /// </summary>
        private sealed record AlgoritmoBenchmark(string Nombre, Action<int[], Contadores> Ordenar,
            string Complejidad, bool CuentaEscrituras);

        /// <summary>
        /// Mensaje que el benchmark (en segundo plano) envía a la ventana:
        /// cuántas mediciones lleva, un texto y, si ya terminó una, la fila de resultados.
        /// </summary>
        private sealed record AvanceBenchmark(int Hechas, string Texto, object[]? Fila, bool Correcto);

        // Semilla fija: los datos aleatorios son siempre los mismos y los resultados se pueden repetir.
        private const int SemillaBenchmark = 12345;

        // Los datos aleatorios del benchmark van de 1 a este valor.
        private const int ValorMaximoBenchmark = 1000;

        private CancellationTokenSource? ctsBenchmark;
        private bool ejecutandoBenchmark;
        private int totalMediciones; // combinaciones algoritmo × n × tipo de datos

        private async void btnEjecutarBenchmark_Click(object? sender, EventArgs e)
        {
            // 1) Leemos las opciones elegidas (esto se hace en el hilo de la ventana).
            List<AlgoritmoBenchmark> algoritmos = new List<AlgoritmoBenchmark>();
            if (chkStooge.Checked)
                algoritmos.Add(new AlgoritmoBenchmark("Stooge Sort", AlgoritmosOrdenamiento.StoogeSort, "Θ(n^2.71)", false));
            if (chkBubble.Checked)
                algoritmos.Add(new AlgoritmoBenchmark("Bubble Sort", AlgoritmosOrdenamiento.BubbleSort, "O(n²)", false));
            if (chkMerge.Checked)
                algoritmos.Add(new AlgoritmoBenchmark("Merge Sort", AlgoritmosOrdenamiento.MergeSort, "O(n log n)", true));
            if (chkQuick.Checked)
                algoritmos.Add(new AlgoritmoBenchmark("Quick Sort", AlgoritmosOrdenamiento.QuickSort,
                    "O(n log n) en promedio, O(n²) en el peor caso", false));

            List<int> tamanos = new List<int>();
            foreach (object elemento in clbTamanos.CheckedItems)
            {
                tamanos.Add(int.Parse(elemento.ToString()!));
            }

            List<string> tipos = new List<string>();
            if (chkOrdenado.Checked) tipos.Add("Ordenado");
            if (chkAleatorio.Checked) tipos.Add("Aleatorio");
            if (chkInverso.Checked) tipos.Add("Inverso");

            if (algoritmos.Count == 0 || tamanos.Count == 0 || tipos.Count == 0)
            {
                MessageBox.Show("Elige al menos un algoritmo, un tamaño de n y un tipo de datos.",
                    "Benchmark", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int repeticiones = (int)nudRepeticiones.Value;

            // 2) Preparamos la ventana.
            dgvResultados.Rows.Clear();
            totalMediciones = algoritmos.Count * tamanos.Count * tipos.Count;
            pbProgreso.Minimum = 0;
            pbProgreso.Maximum = totalMediciones;
            pbProgreso.Value = 0;
            CambiarModoBenchmark(true);

            ctsBenchmark = new CancellationTokenSource();
            CancellationToken token = ctsBenchmark.Token;

            // Progress<T> se encarga de llevar los avisos del segundo plano al hilo de la ventana.
            Progress<AvanceBenchmark> progreso = new Progress<AvanceBenchmark>(MostrarAvanceBenchmark);

            // 3) Ejecutamos en segundo plano (Task.Run) para que la ventana no se congele.
            try
            {
                await Task.Run(() => EjecutarBenchmark(algoritmos, tamanos, tipos, repeticiones, progreso, token), token);
                lblProgreso.Text = $"Benchmark terminado: {totalMediciones} mediciones.";
            }
            catch (OperationCanceledException)
            {
                lblProgreso.Text = "Benchmark cancelado. Se conservan los resultados ya calculados.";
            }
            finally
            {
                ctsBenchmark.Dispose();
                ctsBenchmark = null;
                CambiarModoBenchmark(false);

                if (cerrarAlTerminar)
                {
                    Close(); // el usuario había pedido cerrar la ventana
                }
            }
        }

        private void btnCancelarBenchmark_Click(object? sender, EventArgs e)
        {
            // Pide la cancelación; se detiene al terminar la ejecución en curso.
            ctsBenchmark?.Cancel();
        }

        /// <summary>
        /// Activa o desactiva los controles del benchmark.
        /// </summary>
        private void CambiarModoBenchmark(bool activo)
        {
            ejecutandoBenchmark = activo;
            grpAlgoritmos.Enabled = !activo;
            grpTamanos.Enabled = !activo;
            grpTiposDatos.Enabled = !activo;
            grpRepeticiones.Enabled = !activo;
            btnEjecutarBenchmark.Enabled = !activo;
            btnCancelarBenchmark.Enabled = activo;
        }

        /// <summary>
        /// Se ejecuta en el hilo de la ventana cada vez que el benchmark avisa un avance.
        /// </summary>
        private void MostrarAvanceBenchmark(AvanceBenchmark avance)
        {
            pbProgreso.Value = Math.Min(avance.Hechas, pbProgreso.Maximum);
            lblProgreso.Text = $"{avance.Texto}  ({avance.Hechas} de {totalMediciones})";

            if (avance.Fila != null)
            {
                int indice = dgvResultados.Rows.Add(avance.Fila);
                if (!avance.Correcto)
                {
                    // Si el arreglo no quedó ordenado, la fila se marca en rojo.
                    dgvResultados.Rows[indice].DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
        }

        /// <summary>
        /// El benchmark completo. Corre en segundo plano: aquí NO se tocan controles,
        /// solo se envían avisos con "progreso".
        /// </summary>
        private static void EjecutarBenchmark(List<AlgoritmoBenchmark> algoritmos, List<int> tamanos, List<string> tipos,
            int repeticiones, IProgress<AvanceBenchmark> progreso, CancellationToken token)
        {
            // Calentamiento: cada algoritmo se ejecuta una vez sin medir, para que la
            // compilación JIT (la primera vez que corre un método) no altere el primer resultado.
            progreso.Report(new AvanceBenchmark(0, "Calentamiento (no se mide)…", null, true));
            int[] datosCalentamiento = CrearDatosBenchmark(100, "Aleatorio");
            foreach (AlgoritmoBenchmark algoritmo in algoritmos)
            {
                algoritmo.Ordenar((int[])datosCalentamiento.Clone(), new Contadores());
            }

            int hechas = 0;
            foreach (int n in tamanos)
            {
                foreach (string tipo in tipos)
                {
                    // El mismo arreglo original para todos los algoritmos de esta combinación.
                    int[] original = CrearDatosBenchmark(n, tipo);

                    foreach (AlgoritmoBenchmark algoritmo in algoritmos)
                    {
                        token.ThrowIfCancellationRequested();
                        progreso.Report(new AvanceBenchmark(hechas, $"Midiendo {algoritmo.Nombre}, n = {n}, {tipo}…", null, true));

                        double tiempoTotalMs = 0;
                        Contadores contadores = new Contadores();
                        bool correcto = true;

                        for (int r = 0; r < repeticiones; r++)
                        {
                            token.ThrowIfCancellationRequested();

                            // Cada repetición ordena una COPIA del arreglo original.
                            int[] copia = (int[])original.Clone();
                            contadores = new Contadores();

                            Stopwatch reloj = Stopwatch.StartNew();
                            algoritmo.Ordenar(copia, contadores);
                            reloj.Stop();
                            tiempoTotalMs += reloj.Elapsed.TotalMilliseconds;

                            // Verificamos que el arreglo quedó ordenado.
                            if (!AlgoritmosOrdenamiento.EstaOrdenado(copia))
                            {
                                correcto = false;
                            }
                        }

                        hechas++;

                        // Como los datos son iguales en cada repetición, los contadores también:
                        // se muestran los de la última. El tiempo es el promedio.
                        double promedioMs = tiempoTotalMs / repeticiones;
                        string intercambios = contadores.Intercambios.ToString("N0");
                        if (algoritmo.CuentaEscrituras)
                        {
                            intercambios += " (escrituras)";
                        }

                        object[] fila =
                        {
                            correcto ? algoritmo.Nombre : algoritmo.Nombre + " — ERROR: no quedó ordenado",
                            n,
                            tipo,
                            promedioMs.ToString("F3"),
                            contadores.Comparaciones.ToString("N0"),
                            intercambios,
                            algoritmo.Complejidad
                        };
                        progreso.Report(new AvanceBenchmark(hechas, $"Terminado {algoritmo.Nombre}, n = {n}, {tipo}", fila, correcto));
                    }
                }
            }
        }

        /// <summary>
        /// Crea los datos de prueba del benchmark según el tipo.
        /// </summary>
        private static int[] CrearDatosBenchmark(int n, string tipo)
        {
            int[] a = new int[n];

            if (tipo == "Ordenado")
            {
                // 1, 2, 3, ..., n (mejor caso)
                for (int k = 0; k < n; k++) a[k] = k + 1;
            }
            else if (tipo == "Inverso")
            {
                // n, n-1, ..., 1 (peor caso)
                for (int k = 0; k < n; k++) a[k] = n - k;
            }
            else
            {
                // Aleatorio con semilla fija: siempre salen los mismos números.
                Random azarFijo = new Random(SemillaBenchmark);
                for (int k = 0; k < n; k++) a[k] = azarFijo.Next(1, ValorMaximoBenchmark + 1);
            }

            return a;
        }
    }
}
