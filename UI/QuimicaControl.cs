using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ClasesMultiasignaturaApp.Models;

namespace ClasesMultiasignaturaApp.UI
{
    public class QuimicaControl : UserControl
    {
        private GasIdeal currentGas;

        // Variables de animación
        private System.Windows.Forms.Timer simulationTimer;
        private List<Particle> particles = new List<Particle>();
        private Random rand = new Random();

        // Controles de entrada
        private ComboBox cmbVariableCalcular;
        private NumericUpDown numPresion;
        private NumericUpDown numVolumen;
        private NumericUpDown numMoles;
        private NumericUpDown numTemperatura;
        private ModernButton btnInstanciar;

        // Controles de salida
        private TextBox txtCodigo;
        private Label lblResultadoCalcular;
        private Label lblEnergiaCinetica;
        private Label lblVelocidadHelio;
        private Panel canvasPanel;

        // Variables para simulación de métodos void
        private string lastMethodCall = "";

        private struct Particle
        {
            public float X;
            public float Y;
            public float Vx;
            public float Vy;
        }

        public QuimicaControl()
        {
            InitializeComponent();
            
            // Instanciar un gas inicial por defecto (calcular P)
            cmbVariableCalcular.SelectedIndex = 0; // Presión
            InstanciarObjeto();

            // Iniciar simulador de partículas
            simulationTimer = new System.Windows.Forms.Timer { Interval = 30 }; // ~33 FPS
            simulationTimer.Tick += SimulationTimer_Tick;
            simulationTimer.Start();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(16, 16, 22);

            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

            // ================== PANEL IZQUIERDO: CONTROLES ==================
            FlowLayoutPanel leftPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10),
                AutoScroll = true
            };

            // Título de Atributos
            Label lblInputTitle = new Label
            {
                Text = "Configuración de Variables",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 255),
                Width = 260,
                Height = 25
            };
            leftPanel.Controls.Add(lblInputTitle);

            // Variable a calcular
            leftPanel.Controls.Add(CreateInputLabel("Variable a Calcular (Faltante):"));
            cmbVariableCalcular = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbVariableCalcular.Items.AddRange(new string[] { "Presión (P)", "Volumen (V)", "Moles (n)", "Temperatura (T)" });
            cmbVariableCalcular.SelectedIndexChanged += CmbVariableCalcular_SelectedIndexChanged;
            leftPanel.Controls.Add(cmbVariableCalcular);

            // Presión (P)
            leftPanel.Controls.Add(CreateInputLabel("Presión P (atm):"));
            numPresion = new NumericUpDown
            {
                Minimum = 0.01M,
                Maximum = 100,
                Value = 1.0M,
                DecimalPlaces = 3,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numPresion);

            // Volumen (V)
            leftPanel.Controls.Add(CreateInputLabel("Volumen V (Litros):"));
            numVolumen = new NumericUpDown
            {
                Minimum = 0.1M,
                Maximum = 1000,
                Value = 22.4M,
                DecimalPlaces = 2,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numVolumen);

            // Moles (n)
            leftPanel.Controls.Add(CreateInputLabel("Cantidad Moles n (mol):"));
            numMoles = new NumericUpDown
            {
                Minimum = 0.001M,
                Maximum = 50,
                Value = 1.0M,
                DecimalPlaces = 3,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numMoles);

            // Temperatura (T)
            leftPanel.Controls.Add(CreateInputLabel("Temperatura T (Kelvin):"));
            numTemperatura = new NumericUpDown
            {
                Minimum = 1M,
                Maximum = 2000,
                Value = 273.15M,
                DecimalPlaces = 2,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numTemperatura);

            // Botón Instanciar
            btnInstanciar = new ModernButton
            {
                Text = "🏗️ Construir Gas Ideal",
                Width = 260,
                Height = 40,
                NormalColor = Color.FromArgb(0, 180, 255),
                HoverColor = Color.FromArgb(0, 150, 220),
                PressedColor = Color.FromArgb(0, 120, 180),
                AccentColor = Color.White,
                Margin = new Padding(0, 15, 0, 10)
            };
            btnInstanciar.Click += (s, e) => InstanciarObjeto();
            leftPanel.Controls.Add(btnInstanciar);

            // Visualizador de código
            leftPanel.Controls.Add(CreateInputLabel("Código de Instanciación:"));
            txtCodigo = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Width = 260,
                Height = 90,
                BackColor = Color.FromArgb(24, 24, 34),
                ForeColor = Color.FromArgb(0, 230, 120),
                Font = new Font("Consolas", 8.5F),
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.None
            };
            leftPanel.Controls.Add(txtCodigo);

            // Separador o Título de Métodos
            Label lblMethodsTitle = new Label
            {
                Text = "Métodos del Objeto (Estado)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 80, 80),
                Width = 260,
                Height = 25,
                Margin = new Padding(0, 15, 0, 5)
            };
            leftPanel.Controls.Add(lblMethodsTitle);

            // Método: Calentar/Enfriar Gas
            Panel tempMethodsPanel = new Panel { Width = 260, Height = 35, Margin = new Padding(0, 2, 0, 2) };
            ModernButton btnCalentar = new ModernButton
            {
                Text = "Calentar (+50K)",
                Width = 125,
                Height = 28,
                Location = new Point(0, 1),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnCalentar.Click += (s, e) => {
                if (currentGas == null) return;
                try {
                    currentGas.CalentarGasIsochorico(50.0);
                    lastMethodCall = "gas.CalentarGasIsochorico(50.0); // Calienta 50K (volumen constante)";
                    ActualizarUI();
                    ActualizarVelocidadesParticulas();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al calentar gas");
                }
            };
            ModernButton btnEnfriar = new ModernButton
            {
                Text = "Enfriar (-50K)",
                Width = 125,
                Height = 28,
                Location = new Point(135, 1),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnEnfriar.Click += (s, e) => {
                if (currentGas == null) return;
                try {
                    currentGas.CalentarGasIsochorico(-50.0);
                    lastMethodCall = "gas.CalentarGasIsochorico(-50.0); // Enfría 50K (volumen constante)";
                    ActualizarUI();
                    ActualizarVelocidadesParticulas();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al enfriar gas");
                }
            };
            tempMethodsPanel.Controls.Add(btnCalentar);
            tempMethodsPanel.Controls.Add(btnEnfriar);
            leftPanel.Controls.Add(tempMethodsPanel);

            // Método: RestablecerCondicionesNormales
            ModernButton btnRestablecerNormales = new ModernButton
            {
                Text = "RestablecerCondicionesNormales()",
                Width = 260,
                Height = 28,
                Margin = new Padding(0, 5, 0, 10),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnRestablecerNormales.Click += (s, e) => {
                if (currentGas == null) return;
                try {
                    currentGas.RestablecerCondicionesNormales();
                    lastMethodCall = "gas.RestablecerCondicionesNormales(); // P=1.0 atm, T=273.15K, V=22.4L, n=1.0 mol";
                    ActualizarUI();
                    ActualizarVelocidadesParticulas();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al restablecer gas");
                }
            };
            leftPanel.Controls.Add(btnRestablecerNormales);

            // Explicación de la clase
            Label lblExplicacion = new Label
            {
                Text = "📝 Clase GasIdeal:\n" +
                       "Modelamos la ecuación PV = nRT. Al presionar los métodos void, alteramos la Temperatura o reseteamos todas " +
                       "las condiciones, actualizando inmediatamente la agitación molecular de la simulación.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, 140, 150),
                Width = 260,
                Height = 100,
                Margin = new Padding(0, 10, 0, 0)
            };
            leftPanel.Controls.Add(lblExplicacion);

            mainLayout.Controls.Add(leftPanel, 0, 0);

            // ================== PANEL DERECHO: SIMULACIÓN ==================
            TableLayoutPanel rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Resultados
            ModernPanel resultsPanel = new ModernPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                FillColor = Color.FromArgb(24, 24, 34),
                BorderColor = Color.FromArgb(40, 40, 50)
            };

            TableLayoutPanel resultsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(10)
            };
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            lblResultadoCalcular = CreateResultLabel("Variable Despejada:", "P = 0.00 atm");
            lblEnergiaCinetica = CreateResultLabel("Energía Cinética Prom:", "0.00 J/mol");
            lblVelocidadHelio = CreateResultLabel("V_rms (Helio):", "0.00 m/s");

            resultsLayout.Controls.Add(lblResultadoCalcular, 0, 0);
            resultsLayout.Controls.Add(lblEnergiaCinetica, 1, 0);
            resultsLayout.Controls.Add(lblVelocidadHelio, 2, 0);
            resultsPanel.Controls.Add(resultsLayout);

            rightPanel.Controls.Add(resultsPanel, 0, 0);

            // Canvas Contenedor de Gas
            ModernPanel canvasContainer = new ModernPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                FillColor = Color.FromArgb(20, 20, 28),
                BorderColor = Color.FromArgb(40, 40, 55)
            };

            canvasPanel = new Panel
            {
                Dock = DockStyle.Fill
            };
            canvasPanel.Paint += CanvasPanel_Paint;
            canvasContainer.Controls.Add(canvasPanel);

            rightPanel.Controls.Add(canvasContainer, 0, 1);
            mainLayout.Controls.Add(rightPanel, 1, 0);
            this.Controls.Add(mainLayout);
        }

        private Label CreateInputLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(170, 170, 190),
                Width = 260,
                Height = 18,
                Margin = new Padding(0, 8, 0, 2)
            };
        }

        private Label CreateResultLabel(string title, string initialValue)
        {
            Label lbl = new Label
            {
                Text = $"{title}\n{initialValue}",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 220, 230),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            return lbl;
        }

        private void CmbVariableCalcular_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Habilitar todos los inputs primero
            numPresion.Enabled = true;
            numVolumen.Enabled = true;
            numMoles.Enabled = true;
            numTemperatura.Enabled = true;

            // Deshabilitar la seleccionada
            switch (cmbVariableCalcular.SelectedIndex)
            {
                case 0: numPresion.Enabled = false; break;     // Presión
                case 1: numVolumen.Enabled = false; break;     // Volumen
                case 2: numMoles.Enabled = false; break;       // Moles
                case 3: numTemperatura.Enabled = false; break; // Temperatura
            }
        }

        private void ActualizarVelocidadesParticulas()
        {
            if (currentGas == null || particles.Count == 0) return;

            float speedScale = (float)(Math.Sqrt(currentGas.Temperatura) * 0.25f);
            speedScale = Math.Max(1.0f, Math.Min(speedScale, 15.0f));

            for (int i = 0; i < particles.Count; i++)
            {
                Particle p = particles[i];
                double angle = Math.Atan2(p.Vy, p.Vx);
                p.Vx = (float)Math.Cos(angle) * speedScale;
                p.Vy = (float)Math.Sin(angle) * speedScale;
                particles[i] = p;
            }
        }

        private void ActualizarUI()
        {
            if (currentGas == null) return;

            // Actualizar interfaz con cálculos
            lblEnergiaCinetica.Text = $"Energía Cinética Prom:\n{currentGas.CalcularEnergiaCineticaPromedio():F1} J/mol";
            lblVelocidadHelio.Text = $"V_rms (Helio):\n{currentGas.CalcularVelocidadMediaHelio():F1} m/s";

            if (string.IsNullOrEmpty(lastMethodCall))
            {
                txtCodigo.Text = currentGas.CodigoConstruccion;
            }
            else
            {
                txtCodigo.Text = $"{currentGas.CodigoConstruccion}\r\n\r\n// Llamada a método (Void):\r\n{lastMethodCall}";
            }

            // Mostrar el valor de la variable despejada y sincronizar inputs sin disparar eventos repetidos
            switch (currentGas.VariableCalculada)
            {
                case "Presion":
                    lblResultadoCalcular.Text = $"Variable Despejada:\nP = {currentGas.Presion:F3} atm";
                    if (numPresion.Enabled) numPresion.Value = (decimal)currentGas.Presion;
                    break;
                case "Volumen":
                    lblResultadoCalcular.Text = $"Variable Despejada:\nV = {currentGas.Volumen:F2} L";
                    if (numVolumen.Enabled) numVolumen.Value = (decimal)currentGas.Volumen;
                    break;
                case "Moles":
                    lblResultadoCalcular.Text = $"Variable Despejada:\nn = {currentGas.Moles:F3} mol";
                    if (numMoles.Enabled) numMoles.Value = (decimal)currentGas.Moles;
                    break;
                case "Temperatura":
                    lblResultadoCalcular.Text = $"Variable Despejada:\nT = {currentGas.Temperatura:F1} K";
                    if (numTemperatura.Enabled) numTemperatura.Value = (decimal)currentGas.Temperatura;
                    break;
            }
        }

        private void InstanciarObjeto()
        {
            try
            {
                double? p = cmbVariableCalcular.SelectedIndex == 0 ? (double?)null : (double)numPresion.Value;
                double? v = cmbVariableCalcular.SelectedIndex == 1 ? (double?)null : (double)numVolumen.Value;
                double? n = cmbVariableCalcular.SelectedIndex == 2 ? (double?)null : (double)numMoles.Value;
                double? t = cmbVariableCalcular.SelectedIndex == 3 ? (double?)null : (double)numTemperatura.Value;

                // Crear instancia del Gas
                currentGas = new GasIdeal(p, v, n, t);
                lastMethodCall = "";

                // Guardar en el historial
                MainForm.HistorialObjetos.Add(currentGas);

                // Actualizar interfaz con cálculos
                ActualizarUI();

                // Sincronizar partículas
                InicializarParticulas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al resolver ecuación o construir GasIdeal:\n{ex.Message}", "Excepción en Constructor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InicializarParticulas()
        {
            if (currentGas == null) return;
            particles.Clear();

            // Número de partículas proporcional a los moles (min 10, max 80)
            int numParticles = (int)(currentGas.Moles * 15);
            numParticles = Math.Max(10, Math.Min(numParticles, 80));

            // Velocidad proporcional a la raíz cuadrada de la temperatura
            // Helio V_rms va de ~100 a ~2500 m/s. Escalamos a píxeles (ej: de 1 a 12 px/tick)
            float speedScale = (float)(Math.Sqrt(currentGas.Temperatura) * 0.25f);
            speedScale = Math.Max(1.0f, Math.Min(speedScale, 15.0f));

            // Crear partículas dentro del canvas (temporal, se recalcula en Paint)
            for (int i = 0; i < numParticles; i++)
            {
                double angle = rand.NextDouble() * Math.PI * 2.0;
                particles.Add(new Particle
                {
                    X = rand.Next(50, 200),
                    Y = rand.Next(50, 200),
                    Vx = (float)Math.Cos(angle) * speedScale,
                    Vy = (float)Math.Sin(angle) * speedScale
                });
            }
        }

        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            if (currentGas == null || particles.Count == 0) return;

            // Obtener dimensiones del contenedor según Volumen
            // Escalar volumen a un tamaño de píxeles: V va de 0.1 a 1000 Litros
            // Mapeamos volumen a un porcentaje del canvas (ej. 30% a 95% del ancho/alto)
            int w = canvasPanel.Width;
            int h = canvasPanel.Height;
            if (w <= 0 || h <= 0) return;

            float minSize = 100f;
            float maxSize = Math.Min(w, h) - 40f;
            // Escala logarítmica o lineal
            float containerSize = minSize + (float)((maxSize - minSize) * (Math.Log10(currentGas.Volumen) + 1.0) / 4.0);
            containerSize = Math.Max(minSize, Math.Min(containerSize, maxSize));

            float startX = (w - containerSize) / 2f;
            float startY = (h - containerSize) / 2f;
            float endX = startX + containerSize;
            float endY = startY + containerSize;

            // Mover y rebotar partículas
            for (int i = 0; i < particles.Count; i++)
            {
                Particle p = particles[i];
                p.X += p.Vx;
                p.Y += p.Vy;

                // Asegurar que estén en límites
                if (p.X < startX) { p.X = startX; p.Vx = -p.Vx; }
                if (p.X > endX) { p.X = endX; p.Vx = -p.Vx; }
                if (p.Y < startY) { p.Y = startY; p.Vy = -p.Vy; }
                if (p.Y > endY) { p.Y = endY; p.Vy = -p.Vy; }

                particles[i] = p;
            }

            canvasPanel.Invalidate();
        }

        private void CanvasPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (currentGas == null) return;

            int w = canvasPanel.Width;
            int h = canvasPanel.Height;
            if (w <= 0 || h <= 0) return;

            // Calcular tamaño del contenedor dinámico (igual que en el Tick)
            float minSize = 100f;
            float maxSize = Math.Min(w, h) - 40f;
            float containerSize = minSize + (float)((maxSize - minSize) * (Math.Log10(currentGas.Volumen) + 1.0) / 4.0);
            containerSize = Math.Max(minSize, Math.Min(containerSize, maxSize));

            float startX = (w - containerSize) / 2f;
            float startY = (h - containerSize) / 2f;

            // Dibujar contenedor (caja con borde azul neón)
            RectangleF containerRect = new RectangleF(startX, startY, containerSize, containerSize);
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(12, 12, 18)))
            {
                g.FillRectangle(bgBrush, containerRect);
            }
            using (Pen borderPen = new Pen(Color.FromArgb(0, 180, 255), 2))
            {
                g.DrawRectangle(borderPen, startX, startY, containerSize, containerSize);
            }

            // Leyendas de tamaño
            g.DrawString($"Volumen del Contenedor: {currentGas.Volumen:F1} Litros", this.Font, Brushes.LightGray, startX, startY - 20);
            g.DrawString($"Presión sobre paredes: {currentGas.Presion:F2} atm", this.Font, Brushes.LightGray, startX, startY + containerSize + 5);

            // Dibujar partículas
            // Dependiendo de la temperatura, cambia de color (más frío = cian, más caliente = rojo)
            Color particleColor = Color.FromArgb(0, 255, 204); // Cian neón base
            if (currentGas.Temperatura > 600) // Muy caliente
                particleColor = Color.FromArgb(255, 60, 60);
            else if (currentGas.Temperatura > 373) // Caliente (agua hirviendo)
                particleColor = Color.FromArgb(255, 170, 0); // Naranja
            else if (currentGas.Temperatura < 200) // Muy frío
                particleColor = Color.FromArgb(60, 150, 255); // Azul frío

            using (SolidBrush pBrush = new SolidBrush(particleColor))
            {
                foreach (var p in particles)
                {
                    // Si por redimensionamiento la partícula quedó fuera de la caja, forzarla a entrar
                    float px = Math.Max(startX + 4, Math.Min(p.X, startX + containerSize - 4));
                    float py = Math.Max(startY + 4, Math.Min(p.Y, startY + containerSize - 4));

                    g.FillEllipse(pBrush, px - 3, py - 3, 6, 6);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                simulationTimer?.Stop();
                simulationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
