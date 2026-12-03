namespace StoogeSort
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabPrincipal = new TabControl();
            tabVisualizacion = new TabPage();
            picBarras = new PictureBox();
            pnlLeyenda = new Panel();
            lblLeyendaOrdenado = new Label();
            lblColorOrdenado = new Label();
            lblLeyendaRango = new Label();
            lblColorRango = new Label();
            lblLeyendaIntercambio = new Label();
            lblColorIntercambio = new Label();
            lblLeyendaComparando = new Label();
            lblColorComparando = new Label();
            lblLeyendaNormal = new Label();
            lblColorNormal = new Label();
            pnlLateral = new Panel();
            grpEstadisticas = new GroupBox();
            lblEstado = new Label();
            lblTiempo = new Label();
            lblProfundidad = new Label();
            lblRango = new Label();
            lblLlamadas = new Label();
            lblComparaciones = new Label();
            lblIntercambios = new Label();
            lblNumDatos = new Label();
            grpAcciones = new GroupBox();
            btnDetener = new Button();
            btnIniciar = new Button();
            btnRandomizarPosiciones = new Button();
            btnRandomizarPesos = new Button();
            grpOpciones = new GroupBox();
            btnCargarDatos = new Button();
            txtDatos = new TextBox();
            lblDatos = new Label();
            rdbDescendente = new RadioButton();
            rdbAscendente = new RadioButton();
            lblTipoOrden = new Label();
            chkMostrarPesos = new CheckBox();
            nudElementos = new NumericUpDown();
            lblElementos = new Label();
            trkVelocidad = new TrackBar();
            lblVelocidad = new Label();
            tabBenchmark = new TabPage();
            dgvResultados = new DataGridView();
            colAlgoritmo = new DataGridViewTextBoxColumn();
            colN = new DataGridViewTextBoxColumn();
            colTipoDatos = new DataGridViewTextBoxColumn();
            colTiempo = new DataGridViewTextBoxColumn();
            colComparaciones = new DataGridViewTextBoxColumn();
            colIntercambios = new DataGridViewTextBoxColumn();
            colComplejidad = new DataGridViewTextBoxColumn();
            pnlBenchOpciones = new Panel();
            pbProgreso = new ProgressBar();
            lblProgreso = new Label();
            btnCancelarBenchmark = new Button();
            btnEjecutarBenchmark = new Button();
            grpRepeticiones = new GroupBox();
            nudRepeticiones = new NumericUpDown();
            grpTiposDatos = new GroupBox();
            chkInverso = new CheckBox();
            chkAleatorio = new CheckBox();
            chkOrdenado = new CheckBox();
            grpTamanos = new GroupBox();
            lblAvisoTamanos = new Label();
            clbTamanos = new CheckedListBox();
            grpAlgoritmos = new GroupBox();
            chkQuick = new CheckBox();
            chkMerge = new CheckBox();
            chkBubble = new CheckBox();
            chkStooge = new CheckBox();
            tabPrincipal.SuspendLayout();
            tabVisualizacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBarras).BeginInit();
            pnlLeyenda.SuspendLayout();
            pnlLateral.SuspendLayout();
            grpEstadisticas.SuspendLayout();
            grpAcciones.SuspendLayout();
            grpOpciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudElementos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVelocidad).BeginInit();
            tabBenchmark.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            pnlBenchOpciones.SuspendLayout();
            grpRepeticiones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRepeticiones).BeginInit();
            grpTiposDatos.SuspendLayout();
            grpTamanos.SuspendLayout();
            grpAlgoritmos.SuspendLayout();
            SuspendLayout();
            //
            // tabPrincipal
            //
            tabPrincipal.Controls.Add(tabVisualizacion);
            tabPrincipal.Controls.Add(tabBenchmark);
            tabPrincipal.Dock = DockStyle.Fill;
            tabPrincipal.Location = new Point(0, 0);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(1184, 711);
            tabPrincipal.TabIndex = 0;
            //
            // tabVisualizacion
            //
            tabVisualizacion.Controls.Add(picBarras);
            tabVisualizacion.Controls.Add(pnlLeyenda);
            tabVisualizacion.Controls.Add(pnlLateral);
            tabVisualizacion.Location = new Point(4, 24);
            tabVisualizacion.Name = "tabVisualizacion";
            tabVisualizacion.Padding = new Padding(3);
            tabVisualizacion.Size = new Size(1176, 683);
            tabVisualizacion.TabIndex = 0;
            tabVisualizacion.Text = "Visualización";
            tabVisualizacion.UseVisualStyleBackColor = true;
            //
            // picBarras
            //
            picBarras.BackColor = Color.White;
            picBarras.BorderStyle = BorderStyle.FixedSingle;
            picBarras.Dock = DockStyle.Fill;
            picBarras.Location = new Point(298, 39);
            picBarras.Name = "picBarras";
            picBarras.Size = new Size(875, 641);
            picBarras.TabIndex = 2;
            picBarras.TabStop = false;
            picBarras.Paint += picBarras_Paint;
            picBarras.Resize += picBarras_Resize;
            //
            // pnlLeyenda
            //
            pnlLeyenda.Controls.Add(lblLeyendaOrdenado);
            pnlLeyenda.Controls.Add(lblColorOrdenado);
            pnlLeyenda.Controls.Add(lblLeyendaRango);
            pnlLeyenda.Controls.Add(lblColorRango);
            pnlLeyenda.Controls.Add(lblLeyendaIntercambio);
            pnlLeyenda.Controls.Add(lblColorIntercambio);
            pnlLeyenda.Controls.Add(lblLeyendaComparando);
            pnlLeyenda.Controls.Add(lblColorComparando);
            pnlLeyenda.Controls.Add(lblLeyendaNormal);
            pnlLeyenda.Controls.Add(lblColorNormal);
            pnlLeyenda.Dock = DockStyle.Top;
            pnlLeyenda.Location = new Point(298, 3);
            pnlLeyenda.Name = "pnlLeyenda";
            pnlLeyenda.Size = new Size(875, 36);
            pnlLeyenda.TabIndex = 1;
            //
            // lblLeyendaOrdenado
            //
            lblLeyendaOrdenado.AutoSize = true;
            lblLeyendaOrdenado.Location = new Point(712, 10);
            lblLeyendaOrdenado.Name = "lblLeyendaOrdenado";
            lblLeyendaOrdenado.Size = new Size(131, 15);
            lblLeyendaOrdenado.TabIndex = 9;
            lblLeyendaOrdenado.Text = "Ordenado (al terminar)";
            //
            // lblColorOrdenado
            //
            lblColorOrdenado.BackColor = Color.MediumSeaGreen;
            lblColorOrdenado.BorderStyle = BorderStyle.FixedSingle;
            lblColorOrdenado.Location = new Point(690, 9);
            lblColorOrdenado.Name = "lblColorOrdenado";
            lblColorOrdenado.Size = new Size(18, 18);
            lblColorOrdenado.TabIndex = 8;
            //
            // lblLeyendaRango
            //
            lblLeyendaRango.AutoSize = true;
            lblLeyendaRango.Location = new Point(542, 10);
            lblLeyendaRango.Name = "lblLeyendaRango";
            lblLeyendaRango.Size = new Size(112, 15);
            lblLeyendaRango.TabIndex = 7;
            lblLeyendaRango.Text = "Rango activo [i..j]";
            //
            // lblColorRango
            //
            lblColorRango.BackColor = Color.FromArgb(220, 228, 240);
            lblColorRango.BorderStyle = BorderStyle.FixedSingle;
            lblColorRango.Location = new Point(520, 9);
            lblColorRango.Name = "lblColorRango";
            lblColorRango.Size = new Size(18, 18);
            lblColorRango.TabIndex = 6;
            //
            // lblLeyendaIntercambio
            //
            lblLeyendaIntercambio.AutoSize = true;
            lblLeyendaIntercambio.Location = new Point(357, 10);
            lblLeyendaIntercambio.Name = "lblLeyendaIntercambio";
            lblLeyendaIntercambio.Size = new Size(128, 15);
            lblLeyendaIntercambio.TabIndex = 5;
            lblLeyendaIntercambio.Text = "Recién intercambiadas";
            //
            // lblColorIntercambio
            //
            lblColorIntercambio.BackColor = Color.Crimson;
            lblColorIntercambio.BorderStyle = BorderStyle.FixedSingle;
            lblColorIntercambio.Location = new Point(335, 9);
            lblColorIntercambio.Name = "lblColorIntercambio";
            lblColorIntercambio.Size = new Size(18, 18);
            lblColorIntercambio.TabIndex = 4;
            //
            // lblLeyendaComparando
            //
            lblLeyendaComparando.AutoSize = true;
            lblLeyendaComparando.Location = new Point(152, 10);
            lblLeyendaComparando.Name = "lblLeyendaComparando";
            lblLeyendaComparando.Size = new Size(141, 15);
            lblLeyendaComparando.TabIndex = 3;
            lblLeyendaComparando.Text = "Comparando A[i] y A[j]";
            //
            // lblColorComparando
            //
            lblColorComparando.BackColor = Color.Orange;
            lblColorComparando.BorderStyle = BorderStyle.FixedSingle;
            lblColorComparando.Location = new Point(130, 9);
            lblColorComparando.Name = "lblColorComparando";
            lblColorComparando.Size = new Size(18, 18);
            lblColorComparando.TabIndex = 2;
            //
            // lblLeyendaNormal
            //
            lblLeyendaNormal.AutoSize = true;
            lblLeyendaNormal.Location = new Point(32, 10);
            lblLeyendaNormal.Name = "lblLeyendaNormal";
            lblLeyendaNormal.Size = new Size(47, 15);
            lblLeyendaNormal.TabIndex = 1;
            lblLeyendaNormal.Text = "Normal";
            //
            // lblColorNormal
            //
            lblColorNormal.BackColor = Color.SteelBlue;
            lblColorNormal.BorderStyle = BorderStyle.FixedSingle;
            lblColorNormal.Location = new Point(10, 9);
            lblColorNormal.Name = "lblColorNormal";
            lblColorNormal.Size = new Size(18, 18);
            lblColorNormal.TabIndex = 0;
            //
            // pnlLateral
            //
            pnlLateral.AutoScroll = true;
            pnlLateral.Controls.Add(grpEstadisticas);
            pnlLateral.Controls.Add(grpAcciones);
            pnlLateral.Controls.Add(grpOpciones);
            pnlLateral.Dock = DockStyle.Left;
            pnlLateral.Location = new Point(3, 3);
            pnlLateral.Name = "pnlLateral";
            pnlLateral.Size = new Size(295, 677);
            pnlLateral.TabIndex = 0;
            //
            // grpEstadisticas
            //
            grpEstadisticas.Controls.Add(lblEstado);
            grpEstadisticas.Controls.Add(lblTiempo);
            grpEstadisticas.Controls.Add(lblProfundidad);
            grpEstadisticas.Controls.Add(lblRango);
            grpEstadisticas.Controls.Add(lblLlamadas);
            grpEstadisticas.Controls.Add(lblComparaciones);
            grpEstadisticas.Controls.Add(lblIntercambios);
            grpEstadisticas.Controls.Add(lblNumDatos);
            grpEstadisticas.Location = new Point(6, 460);
            grpEstadisticas.Name = "grpEstadisticas";
            grpEstadisticas.Size = new Size(266, 208);
            grpEstadisticas.TabIndex = 2;
            grpEstadisticas.TabStop = false;
            grpEstadisticas.Text = "Estadísticas";
            //
            // lblEstado
            //
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstado.Location = new Point(12, 178);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(83, 15);
            lblEstado.TabIndex = 7;
            lblEstado.Text = "Estado: Listo";
            //
            // lblTiempo
            //
            lblTiempo.AutoSize = true;
            lblTiempo.Location = new Point(12, 156);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(175, 15);
            lblTiempo.TabIndex = 6;
            lblTiempo.Text = "Tiempo transcurrido: 00:00.000";
            //
            // lblProfundidad
            //
            lblProfundidad.AutoSize = true;
            lblProfundidad.Location = new Point(12, 134);
            lblProfundidad.Name = "lblProfundidad";
            lblProfundidad.Size = new Size(124, 15);
            lblProfundidad.TabIndex = 5;
            lblProfundidad.Text = "Profundidad actual: —";
            //
            // lblRango
            //
            lblRango.AutoSize = true;
            lblRango.Location = new Point(12, 112);
            lblRango.Name = "lblRango";
            lblRango.Size = new Size(94, 15);
            lblRango.TabIndex = 4;
            lblRango.Text = "Rango actual: —";
            //
            // lblLlamadas
            //
            lblLlamadas.AutoSize = true;
            lblLlamadas.Location = new Point(12, 90);
            lblLlamadas.Name = "lblLlamadas";
            lblLlamadas.Size = new Size(126, 15);
            lblLlamadas.TabIndex = 3;
            lblLlamadas.Text = "Llamadas recursivas: 0";
            //
            // lblComparaciones
            //
            lblComparaciones.AutoSize = true;
            lblComparaciones.Location = new Point(12, 68);
            lblComparaciones.Name = "lblComparaciones";
            lblComparaciones.Size = new Size(103, 15);
            lblComparaciones.TabIndex = 2;
            lblComparaciones.Text = "Comparaciones: 0";
            //
            // lblIntercambios
            //
            lblIntercambios.AutoSize = true;
            lblIntercambios.Location = new Point(12, 46);
            lblIntercambios.Name = "lblIntercambios";
            lblIntercambios.Size = new Size(131, 15);
            lblIntercambios.TabIndex = 1;
            lblIntercambios.Text = "Intercambios (saltos): 0";
            //
            // lblNumDatos
            //
            lblNumDatos.AutoSize = true;
            lblNumDatos.Location = new Point(12, 24);
            lblNumDatos.Name = "lblNumDatos";
            lblNumDatos.Size = new Size(116, 15);
            lblNumDatos.TabIndex = 0;
            lblNumDatos.Text = "Número de datos: 20";
            //
            // grpAcciones
            //
            grpAcciones.Controls.Add(btnDetener);
            grpAcciones.Controls.Add(btnIniciar);
            grpAcciones.Controls.Add(btnRandomizarPosiciones);
            grpAcciones.Controls.Add(btnRandomizarPesos);
            grpAcciones.Location = new Point(6, 332);
            grpAcciones.Name = "grpAcciones";
            grpAcciones.Size = new Size(266, 122);
            grpAcciones.TabIndex = 1;
            grpAcciones.TabStop = false;
            grpAcciones.Text = "Acciones";
            //
            // btnDetener
            //
            btnDetener.Enabled = false;
            btnDetener.Location = new Point(136, 72);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(118, 40);
            btnDetener.TabIndex = 3;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            //
            // btnIniciar
            //
            btnIniciar.Location = new Point(12, 72);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(118, 40);
            btnIniciar.TabIndex = 2;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            //
            // btnRandomizarPosiciones
            //
            btnRandomizarPosiciones.Location = new Point(136, 24);
            btnRandomizarPosiciones.Name = "btnRandomizarPosiciones";
            btnRandomizarPosiciones.Size = new Size(118, 40);
            btnRandomizarPosiciones.TabIndex = 1;
            btnRandomizarPosiciones.Text = "Randomizar posiciones";
            btnRandomizarPosiciones.UseVisualStyleBackColor = true;
            btnRandomizarPosiciones.Click += btnRandomizarPosiciones_Click;
            //
            // btnRandomizarPesos
            //
            btnRandomizarPesos.Location = new Point(12, 24);
            btnRandomizarPesos.Name = "btnRandomizarPesos";
            btnRandomizarPesos.Size = new Size(118, 40);
            btnRandomizarPesos.TabIndex = 0;
            btnRandomizarPesos.Text = "Randomizar pesos";
            btnRandomizarPesos.UseVisualStyleBackColor = true;
            btnRandomizarPesos.Click += btnRandomizarPesos_Click;
            //
            // grpOpciones
            //
            grpOpciones.Controls.Add(btnCargarDatos);
            grpOpciones.Controls.Add(txtDatos);
            grpOpciones.Controls.Add(lblDatos);
            grpOpciones.Controls.Add(rdbDescendente);
            grpOpciones.Controls.Add(rdbAscendente);
            grpOpciones.Controls.Add(lblTipoOrden);
            grpOpciones.Controls.Add(chkMostrarPesos);
            grpOpciones.Controls.Add(nudElementos);
            grpOpciones.Controls.Add(lblElementos);
            grpOpciones.Controls.Add(trkVelocidad);
            grpOpciones.Controls.Add(lblVelocidad);
            grpOpciones.Location = new Point(6, 6);
            grpOpciones.Name = "grpOpciones";
            grpOpciones.Size = new Size(266, 320);
            grpOpciones.TabIndex = 0;
            grpOpciones.TabStop = false;
            grpOpciones.Text = "Opciones";
            //
            // btnCargarDatos
            //
            btnCargarDatos.Location = new Point(12, 278);
            btnCargarDatos.Name = "btnCargarDatos";
            btnCargarDatos.Size = new Size(242, 30);
            btnCargarDatos.TabIndex = 10;
            btnCargarDatos.Text = "Cargar datos";
            btnCargarDatos.UseVisualStyleBackColor = true;
            btnCargarDatos.Click += btnCargarDatos_Click;
            //
            // txtDatos
            //
            txtDatos.Location = new Point(12, 248);
            txtDatos.Name = "txtDatos";
            txtDatos.PlaceholderText = "Ej.: 5, 1, 4, 2, 3";
            txtDatos.Size = new Size(242, 23);
            txtDatos.TabIndex = 9;
            //
            // lblDatos
            //
            lblDatos.AutoSize = true;
            lblDatos.Location = new Point(12, 228);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(209, 15);
            lblDatos.TabIndex = 8;
            lblDatos.Text = "Datos propios (separados por comas):";
            //
            // rdbDescendente
            //
            rdbDescendente.Appearance = Appearance.Button;
            rdbDescendente.Location = new Point(136, 186);
            rdbDescendente.Name = "rdbDescendente";
            rdbDescendente.Size = new Size(118, 30);
            rdbDescendente.TabIndex = 7;
            rdbDescendente.Text = "Descendente";
            rdbDescendente.TextAlign = ContentAlignment.MiddleCenter;
            rdbDescendente.UseVisualStyleBackColor = true;
            //
            // rdbAscendente
            //
            rdbAscendente.Appearance = Appearance.Button;
            rdbAscendente.Checked = true;
            rdbAscendente.Location = new Point(12, 186);
            rdbAscendente.Name = "rdbAscendente";
            rdbAscendente.Size = new Size(118, 30);
            rdbAscendente.TabIndex = 6;
            rdbAscendente.TabStop = true;
            rdbAscendente.Text = "Ascendente";
            rdbAscendente.TextAlign = ContentAlignment.MiddleCenter;
            rdbAscendente.UseVisualStyleBackColor = true;
            //
            // lblTipoOrden
            //
            lblTipoOrden.AutoSize = true;
            lblTipoOrden.Location = new Point(12, 166);
            lblTipoOrden.Name = "lblTipoOrden";
            lblTipoOrden.Size = new Size(84, 15);
            lblTipoOrden.TabIndex = 5;
            lblTipoOrden.Text = "Tipo de orden:";
            //
            // chkMostrarPesos
            //
            chkMostrarPesos.AutoSize = true;
            chkMostrarPesos.Checked = true;
            chkMostrarPesos.CheckState = CheckState.Checked;
            chkMostrarPesos.Location = new Point(12, 134);
            chkMostrarPesos.Name = "chkMostrarPesos";
            chkMostrarPesos.Size = new Size(101, 19);
            chkMostrarPesos.TabIndex = 4;
            chkMostrarPesos.Text = "Mostrar pesos";
            chkMostrarPesos.UseVisualStyleBackColor = true;
            chkMostrarPesos.CheckedChanged += chkMostrarPesos_CheckedChanged;
            //
            // nudElementos
            //
            nudElementos.Location = new Point(164, 100);
            nudElementos.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudElementos.Name = "nudElementos";
            nudElementos.Size = new Size(90, 23);
            nudElementos.TabIndex = 3;
            nudElementos.Value = new decimal(new int[] { 20, 0, 0, 0 });
            nudElementos.ValueChanged += nudElementos_ValueChanged;
            //
            // lblElementos
            //
            lblElementos.AutoSize = true;
            lblElementos.Location = new Point(12, 102);
            lblElementos.Name = "lblElementos";
            lblElementos.Size = new Size(126, 15);
            lblElementos.TabIndex = 2;
            lblElementos.Text = "Número de elementos:";
            //
            // trkVelocidad
            //
            trkVelocidad.LargeChange = 50;
            trkVelocidad.Location = new Point(12, 44);
            trkVelocidad.Maximum = 500;
            trkVelocidad.Name = "trkVelocidad";
            trkVelocidad.Size = new Size(242, 45);
            trkVelocidad.SmallChange = 10;
            trkVelocidad.TabIndex = 1;
            trkVelocidad.TickFrequency = 50;
            trkVelocidad.Value = 100;
            trkVelocidad.ValueChanged += trkVelocidad_ValueChanged;
            //
            // lblVelocidad
            //
            lblVelocidad.AutoSize = true;
            lblVelocidad.Location = new Point(12, 24);
            lblVelocidad.Name = "lblVelocidad";
            lblVelocidad.Size = new Size(156, 15);
            lblVelocidad.TabIndex = 0;
            lblVelocidad.Text = "Velocidad: 100 ms por paso";
            //
            // tabBenchmark
            //
            tabBenchmark.Controls.Add(dgvResultados);
            tabBenchmark.Controls.Add(pnlBenchOpciones);
            tabBenchmark.Location = new Point(4, 24);
            tabBenchmark.Name = "tabBenchmark";
            tabBenchmark.Padding = new Padding(3);
            tabBenchmark.Size = new Size(1176, 683);
            tabBenchmark.TabIndex = 1;
            tabBenchmark.Text = "Benchmark";
            tabBenchmark.UseVisualStyleBackColor = true;
            //
            // dgvResultados
            //
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = Color.White;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colAlgoritmo, colN, colTipoDatos, colTiempo, colComparaciones, colIntercambios, colComplejidad });
            dgvResultados.Dock = DockStyle.Fill;
            dgvResultados.Location = new Point(3, 247);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Size = new Size(1170, 433);
            dgvResultados.TabIndex = 1;
            //
            // colAlgoritmo
            //
            colAlgoritmo.FillWeight = 120F;
            colAlgoritmo.HeaderText = "Algoritmo";
            colAlgoritmo.Name = "colAlgoritmo";
            colAlgoritmo.ReadOnly = true;
            //
            // colN
            //
            colN.FillWeight = 50F;
            colN.HeaderText = "n";
            colN.Name = "colN";
            colN.ReadOnly = true;
            //
            // colTipoDatos
            //
            colTipoDatos.HeaderText = "Tipo de datos";
            colTipoDatos.Name = "colTipoDatos";
            colTipoDatos.ReadOnly = true;
            //
            // colTiempo
            //
            colTiempo.HeaderText = "Tiempo promedio (ms)";
            colTiempo.Name = "colTiempo";
            colTiempo.ReadOnly = true;
            //
            // colComparaciones
            //
            colComparaciones.HeaderText = "Comparaciones";
            colComparaciones.Name = "colComparaciones";
            colComparaciones.ReadOnly = true;
            //
            // colIntercambios
            //
            colIntercambios.FillWeight = 120F;
            colIntercambios.HeaderText = "Intercambios / escrituras";
            colIntercambios.Name = "colIntercambios";
            colIntercambios.ReadOnly = true;
            //
            // colComplejidad
            //
            colComplejidad.FillWeight = 150F;
            colComplejidad.HeaderText = "Complejidad teórica";
            colComplejidad.Name = "colComplejidad";
            colComplejidad.ReadOnly = true;
            //
            // pnlBenchOpciones
            //
            pnlBenchOpciones.Controls.Add(pbProgreso);
            pnlBenchOpciones.Controls.Add(lblProgreso);
            pnlBenchOpciones.Controls.Add(btnCancelarBenchmark);
            pnlBenchOpciones.Controls.Add(btnEjecutarBenchmark);
            pnlBenchOpciones.Controls.Add(grpRepeticiones);
            pnlBenchOpciones.Controls.Add(grpTiposDatos);
            pnlBenchOpciones.Controls.Add(grpTamanos);
            pnlBenchOpciones.Controls.Add(grpAlgoritmos);
            pnlBenchOpciones.Dock = DockStyle.Top;
            pnlBenchOpciones.Location = new Point(3, 3);
            pnlBenchOpciones.Name = "pnlBenchOpciones";
            pnlBenchOpciones.Size = new Size(1170, 244);
            pnlBenchOpciones.TabIndex = 0;
            //
            // pbProgreso
            //
            pbProgreso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pbProgreso.Location = new Point(6, 212);
            pbProgreso.Name = "pbProgreso";
            pbProgreso.Size = new Size(1158, 23);
            pbProgreso.TabIndex = 7;
            //
            // lblProgreso
            //
            lblProgreso.AutoSize = true;
            lblProgreso.Location = new Point(6, 192);
            lblProgreso.Name = "lblProgreso";
            lblProgreso.Size = new Size(116, 15);
            lblProgreso.TabIndex = 6;
            lblProgreso.Text = "Listo para ejecutar.";
            //
            // btnCancelarBenchmark
            //
            btnCancelarBenchmark.Enabled = false;
            btnCancelarBenchmark.Location = new Point(836, 118);
            btnCancelarBenchmark.Name = "btnCancelarBenchmark";
            btnCancelarBenchmark.Size = new Size(170, 36);
            btnCancelarBenchmark.TabIndex = 5;
            btnCancelarBenchmark.Text = "Cancelar";
            btnCancelarBenchmark.UseVisualStyleBackColor = true;
            btnCancelarBenchmark.Click += btnCancelarBenchmark_Click;
            //
            // btnEjecutarBenchmark
            //
            btnEjecutarBenchmark.Location = new Point(836, 76);
            btnEjecutarBenchmark.Name = "btnEjecutarBenchmark";
            btnEjecutarBenchmark.Size = new Size(170, 36);
            btnEjecutarBenchmark.TabIndex = 4;
            btnEjecutarBenchmark.Text = "Ejecutar benchmark";
            btnEjecutarBenchmark.UseVisualStyleBackColor = true;
            btnEjecutarBenchmark.Click += btnEjecutarBenchmark_Click;
            //
            // grpRepeticiones
            //
            grpRepeticiones.Controls.Add(nudRepeticiones);
            grpRepeticiones.Location = new Point(836, 6);
            grpRepeticiones.Name = "grpRepeticiones";
            grpRepeticiones.Size = new Size(170, 60);
            grpRepeticiones.TabIndex = 3;
            grpRepeticiones.TabStop = false;
            grpRepeticiones.Text = "Repeticiones";
            //
            // nudRepeticiones
            //
            nudRepeticiones.Location = new Point(12, 24);
            nudRepeticiones.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudRepeticiones.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRepeticiones.Name = "nudRepeticiones";
            nudRepeticiones.Size = new Size(146, 23);
            nudRepeticiones.TabIndex = 0;
            nudRepeticiones.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // grpTiposDatos
            //
            grpTiposDatos.Controls.Add(chkInverso);
            grpTiposDatos.Controls.Add(chkAleatorio);
            grpTiposDatos.Controls.Add(chkOrdenado);
            grpTiposDatos.Location = new Point(600, 6);
            grpTiposDatos.Name = "grpTiposDatos";
            grpTiposDatos.Size = new Size(220, 120);
            grpTiposDatos.TabIndex = 2;
            grpTiposDatos.TabStop = false;
            grpTiposDatos.Text = "Tipos de datos";
            //
            // chkInverso
            //
            chkInverso.AutoSize = true;
            chkInverso.Checked = true;
            chkInverso.CheckState = CheckState.Checked;
            chkInverso.Location = new Point(12, 84);
            chkInverso.Name = "chkInverso";
            chkInverso.Size = new Size(128, 19);
            chkInverso.TabIndex = 2;
            chkInverso.Text = "Inverso (peor caso)";
            chkInverso.UseVisualStyleBackColor = true;
            //
            // chkAleatorio
            //
            chkAleatorio.AutoSize = true;
            chkAleatorio.Checked = true;
            chkAleatorio.CheckState = CheckState.Checked;
            chkAleatorio.Location = new Point(12, 56);
            chkAleatorio.Name = "chkAleatorio";
            chkAleatorio.Size = new Size(166, 19);
            chkAleatorio.TabIndex = 1;
            chkAleatorio.Text = "Aleatorio (caso promedio)";
            chkAleatorio.UseVisualStyleBackColor = true;
            //
            // chkOrdenado
            //
            chkOrdenado.AutoSize = true;
            chkOrdenado.Checked = true;
            chkOrdenado.CheckState = CheckState.Checked;
            chkOrdenado.Location = new Point(12, 28);
            chkOrdenado.Name = "chkOrdenado";
            chkOrdenado.Size = new Size(150, 19);
            chkOrdenado.TabIndex = 0;
            chkOrdenado.Text = "Ordenado (mejor caso)";
            chkOrdenado.UseVisualStyleBackColor = true;
            //
            // grpTamanos
            //
            grpTamanos.Controls.Add(lblAvisoTamanos);
            grpTamanos.Controls.Add(clbTamanos);
            grpTamanos.Location = new Point(250, 6);
            grpTamanos.Name = "grpTamanos";
            grpTamanos.Size = new Size(334, 180);
            grpTamanos.TabIndex = 1;
            grpTamanos.TabStop = false;
            grpTamanos.Text = "Tamaños de n";
            //
            // lblAvisoTamanos
            //
            lblAvisoTamanos.ForeColor = Color.DarkRed;
            lblAvisoTamanos.Location = new Point(130, 24);
            lblAvisoTamanos.Name = "lblAvisoTamanos";
            lblAvisoTamanos.Size = new Size(192, 80);
            lblAvisoTamanos.TabIndex = 1;
            lblAvisoTamanos.Text = "Aviso: Stooge Sort con 1000 elementos puede tardar varios segundos.";
            //
            // clbTamanos
            //
            clbTamanos.CheckOnClick = true;
            clbTamanos.FormattingEnabled = true;
            clbTamanos.Items.AddRange(new object[] { "10", "20", "50", "100", "200", "500", "1000" });
            clbTamanos.Location = new Point(12, 24);
            clbTamanos.Name = "clbTamanos";
            clbTamanos.Size = new Size(106, 130);
            clbTamanos.TabIndex = 0;
            //
            // grpAlgoritmos
            //
            grpAlgoritmos.Controls.Add(chkQuick);
            grpAlgoritmos.Controls.Add(chkMerge);
            grpAlgoritmos.Controls.Add(chkBubble);
            grpAlgoritmos.Controls.Add(chkStooge);
            grpAlgoritmos.Location = new Point(6, 6);
            grpAlgoritmos.Name = "grpAlgoritmos";
            grpAlgoritmos.Size = new Size(228, 150);
            grpAlgoritmos.TabIndex = 0;
            grpAlgoritmos.TabStop = false;
            grpAlgoritmos.Text = "Algoritmos";
            //
            // chkQuick
            //
            chkQuick.AutoSize = true;
            chkQuick.Checked = true;
            chkQuick.CheckState = CheckState.Checked;
            chkQuick.Location = new Point(12, 112);
            chkQuick.Name = "chkQuick";
            chkQuick.Size = new Size(170, 19);
            chkQuick.TabIndex = 3;
            chkQuick.Text = "Quick Sort (pivote central)";
            chkQuick.UseVisualStyleBackColor = true;
            //
            // chkMerge
            //
            chkMerge.AutoSize = true;
            chkMerge.Checked = true;
            chkMerge.CheckState = CheckState.Checked;
            chkMerge.Location = new Point(12, 84);
            chkMerge.Name = "chkMerge";
            chkMerge.Size = new Size(88, 19);
            chkMerge.TabIndex = 2;
            chkMerge.Text = "Merge Sort";
            chkMerge.UseVisualStyleBackColor = true;
            //
            // chkBubble
            //
            chkBubble.AutoSize = true;
            chkBubble.Checked = true;
            chkBubble.CheckState = CheckState.Checked;
            chkBubble.Location = new Point(12, 56);
            chkBubble.Name = "chkBubble";
            chkBubble.Size = new Size(89, 19);
            chkBubble.TabIndex = 1;
            chkBubble.Text = "Bubble Sort";
            chkBubble.UseVisualStyleBackColor = true;
            //
            // chkStooge
            //
            chkStooge.AutoSize = true;
            chkStooge.Checked = true;
            chkStooge.CheckState = CheckState.Checked;
            chkStooge.Location = new Point(12, 28);
            chkStooge.Name = "chkStooge";
            chkStooge.Size = new Size(90, 19);
            chkStooge.TabIndex = 0;
            chkStooge.Text = "Stooge Sort";
            chkStooge.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 711);
            Controls.Add(tabPrincipal);
            MinimumSize = new Size(1000, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Visualizador de Stooge Sort";
            FormClosing += Form1_FormClosing;
            tabPrincipal.ResumeLayout(false);
            tabVisualizacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picBarras).EndInit();
            pnlLeyenda.ResumeLayout(false);
            pnlLeyenda.PerformLayout();
            pnlLateral.ResumeLayout(false);
            grpEstadisticas.ResumeLayout(false);
            grpEstadisticas.PerformLayout();
            grpAcciones.ResumeLayout(false);
            grpOpciones.ResumeLayout(false);
            grpOpciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudElementos).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVelocidad).EndInit();
            tabBenchmark.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            pnlBenchOpciones.ResumeLayout(false);
            pnlBenchOpciones.PerformLayout();
            grpRepeticiones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudRepeticiones).EndInit();
            grpTiposDatos.ResumeLayout(false);
            grpTiposDatos.PerformLayout();
            grpTamanos.ResumeLayout(false);
            grpAlgoritmos.ResumeLayout(false);
            grpAlgoritmos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabPrincipal;
        private TabPage tabVisualizacion;
        private TabPage tabBenchmark;
        private PictureBox picBarras;
        private Panel pnlLeyenda;
        private Label lblColorNormal;
        private Label lblLeyendaNormal;
        private Label lblColorComparando;
        private Label lblLeyendaComparando;
        private Label lblColorIntercambio;
        private Label lblLeyendaIntercambio;
        private Label lblColorRango;
        private Label lblLeyendaRango;
        private Label lblColorOrdenado;
        private Label lblLeyendaOrdenado;
        private Panel pnlLateral;
        private GroupBox grpOpciones;
        private Label lblVelocidad;
        private TrackBar trkVelocidad;
        private Label lblElementos;
        private NumericUpDown nudElementos;
        private CheckBox chkMostrarPesos;
        private Label lblTipoOrden;
        private RadioButton rdbAscendente;
        private RadioButton rdbDescendente;
        private Label lblDatos;
        private TextBox txtDatos;
        private Button btnCargarDatos;
        private GroupBox grpAcciones;
        private Button btnRandomizarPesos;
        private Button btnRandomizarPosiciones;
        private Button btnIniciar;
        private Button btnDetener;
        private GroupBox grpEstadisticas;
        private Label lblNumDatos;
        private Label lblIntercambios;
        private Label lblComparaciones;
        private Label lblLlamadas;
        private Label lblRango;
        private Label lblProfundidad;
        private Label lblTiempo;
        private Label lblEstado;
        private Panel pnlBenchOpciones;
        private GroupBox grpAlgoritmos;
        private CheckBox chkStooge;
        private CheckBox chkBubble;
        private CheckBox chkMerge;
        private CheckBox chkQuick;
        private GroupBox grpTamanos;
        private CheckedListBox clbTamanos;
        private Label lblAvisoTamanos;
        private GroupBox grpTiposDatos;
        private CheckBox chkOrdenado;
        private CheckBox chkAleatorio;
        private CheckBox chkInverso;
        private GroupBox grpRepeticiones;
        private NumericUpDown nudRepeticiones;
        private Button btnEjecutarBenchmark;
        private Button btnCancelarBenchmark;
        private Label lblProgreso;
        private ProgressBar pbProgreso;
        private DataGridView dgvResultados;
        private DataGridViewTextBoxColumn colAlgoritmo;
        private DataGridViewTextBoxColumn colN;
        private DataGridViewTextBoxColumn colTipoDatos;
        private DataGridViewTextBoxColumn colTiempo;
        private DataGridViewTextBoxColumn colComparaciones;
        private DataGridViewTextBoxColumn colIntercambios;
        private DataGridViewTextBoxColumn colComplejidad;
    }
}
