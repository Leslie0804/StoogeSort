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
            tabBenchmark.Location = new Point(4, 24);
            tabBenchmark.Name = "tabBenchmark";
            tabBenchmark.Padding = new Padding(3);
            tabBenchmark.Size = new Size(1176, 683);
            tabBenchmark.TabIndex = 1;
            tabBenchmark.Text = "Benchmark";
            tabBenchmark.UseVisualStyleBackColor = true;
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
    }
}
