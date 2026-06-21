using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ClasesMultiasignaturaApp.Models;

namespace ClasesMultiasignaturaApp.UI
{
    public class FisicaControl : UserControl
    {
        // Instancia actual del objeto
        private Proyectil currentProyectil;

        // Variables de animación
        private System.Windows.Forms.Timer animationTimer;
        private double animationTime = 0;
        private bool isAnimating = false;

        // Controles de entrada
        private NumericUpDown numVelocidad;
        private NumericUpDown numAngulo;
        private NumericUpDown numGravedad;
        private ModernButton btnInstanciar;
        private ModernButton btnAnimar;

        // Controles para métodos void
        private NumericUpDown numNuevaGravedad;
        private string lastMethodCall = "";

        // Controles de salida / código
        private TextBox txtCodigo;
        private Label lblAlcance;
        private Label lblAltura;
        private Label lblTiempo;
        private Panel canvasPanel;

        public FisicaControl()
        {
            InitializeComponent();
            
            // Instanciar un proyectil inicial por defecto
            InstanciarObjeto(30, 45, 9.81, false);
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
                Text = "Atributos del Objeto",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 255),
                Width = 260,
                Height = 25
            };
            leftPanel.Controls.Add(lblInputTitle);

            // Control de Velocidad Inicial
            leftPanel.Controls.Add(CreateInputLabel("Velocidad Inicial (m/s):"));
            numVelocidad = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 150,
                Value = 30,
                DecimalPlaces = 1,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numVelocidad);

            // Control de Ángulo de Lanzamiento
            leftPanel.Controls.Add(CreateInputLabel("Ángulo de Lanzamiento (0° - 90°):"));
            numAngulo = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 90,
                Value = 45,
                DecimalPlaces = 1,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numAngulo);

            // Control de Gravedad
            leftPanel.Controls.Add(CreateInputLabel("Gravedad (m/s²):"));
            numGravedad = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 30,
                Value = 9.81M,
                DecimalPlaces = 2,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numGravedad);

            // Botón Instanciar
            btnInstanciar = new ModernButton
            {
                Text = "🏗️ Construir Objeto",
                Width = 260,
                Height = 40,
                NormalColor = Color.FromArgb(0, 180, 255),
                HoverColor = Color.FromArgb(0, 150, 220),
                PressedColor = Color.FromArgb(0, 120, 180),
                AccentColor = Color.White,
                Margin = new Padding(0, 15, 0, 10)
            };
            btnInstanciar.Click += BtnInstanciar_Click;
            leftPanel.Controls.Add(btnInstanciar);

            // Visualizador de código de instanciación
            leftPanel.Controls.Add(CreateInputLabel("Código de Instanciación:"));
            txtCodigo = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Width = 260,
                Height = 80,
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

            // Método: CambiarGravedad
            leftPanel.Controls.Add(CreateInputLabel("Nueva Gravedad (m/s²):"));
            
            Panel gravityMethodPanel = new Panel { Width = 260, Height = 35, Margin = new Padding(0, 2, 0, 2) };
            numNuevaGravedad = new NumericUpDown
            {
                Minimum = 0.1M,
                Maximum = 30,
                Value = 1.62M, // Luna por defecto
                DecimalPlaces = 2,
                Width = 90,
                Location = new Point(0, 3),
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            ModernButton btnCambiarGravedad = new ModernButton
            {
                Text = "CambiarGravedad(g)",
                Width = 160,
                Height = 28,
                Location = new Point(100, 1),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnCambiarGravedad.Click += (s, e) => {
                if (currentProyectil == null) return;
                double newG = (double)numNuevaGravedad.Value;
                try {
                    currentProyectil.CambiarGravedad(newG);
                    lastMethodCall = $"proyectil.CambiarGravedad({newG:F2});";
                    ActualizarUI();
                    ReiniciarAnimacion();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al llamar método");
                }
            };
            gravityMethodPanel.Controls.Add(numNuevaGravedad);
            gravityMethodPanel.Controls.Add(btnCambiarGravedad);
            leftPanel.Controls.Add(gravityMethodPanel);

            // Método: ResetearGravedad
            ModernButton btnResetearGravedad = new ModernButton
            {
                Text = "ResetearGravedad()",
                Width = 260,
                Height = 28,
                Margin = new Padding(0, 5, 0, 10),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnResetearGravedad.Click += (s, e) => {
                if (currentProyectil == null) return;
                try {
                    currentProyectil.ResetearGravedad();
                    lastMethodCall = "proyectil.ResetearGravedad();";
                    numNuevaGravedad.Value = 9.81M;
                    ActualizarUI();
                    ReiniciarAnimacion();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al llamar método");
                }
            };
            leftPanel.Controls.Add(btnResetearGravedad);

            // Explicación de la clase en C#
            Label lblExplicacion = new Label
            {
                Text = "📝 Clase Proyectil:\n" +
                       "Al instanciar esta clase en memoria, se ejecuta el Constructor guardando los atributos. " +
                       "Luego, llamando a métodos void (como CambiarGravedad) alteras su estado interno, cambiando " +
                       "dinámicamente los resultados de los métodos de cálculo y de la simulación visual.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, 140, 150),
                Width = 260,
                Height = 110,
                Margin = new Padding(0, 10, 0, 0)
            };
            leftPanel.Controls.Add(lblExplicacion);

            mainLayout.Controls.Add(leftPanel, 0, 0);

            // ================== PANEL DERECHO: VISUALIZACIÓN ==================
            TableLayoutPanel rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Tarjeta de Resultados (Arriba)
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
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));

            lblAlcance = CreateResultLabel("Alcance Máximo:", "0.00 m");
            lblAltura = CreateResultLabel("Altura Máxima:", "0.00 m");
            lblTiempo = CreateResultLabel("Tiempo de Vuelo:", "0.00 s");

            resultsLayout.Controls.Add(lblAlcance, 0, 0);
            resultsLayout.Controls.Add(lblAltura, 1, 0);
            resultsLayout.Controls.Add(lblTiempo, 2, 0);
            resultsPanel.Controls.Add(resultsLayout);

            rightPanel.Controls.Add(resultsPanel, 0, 0);

            // Canvas de Trayectoria (Abajo)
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

            // Botón de Animar encima del canvas
            btnAnimar = new ModernButton
            {
                Text = "▶️ Simular Vuelo",
                Size = new Size(130, 30),
                Location = new Point(15, 15),
                NormalColor = Color.FromArgb(40, 40, 55),
                HoverColor = Color.FromArgb(50, 50, 70),
                PressedColor = Color.FromArgb(20, 20, 30),
                AccentColor = Color.FromArgb(0, 180, 255)
            };
            btnAnimar.Click += BtnAnimar_Click;

            // Asegurarnos de que el botón de animar flote arriba
            canvasPanel.Controls.Add(btnAnimar);
            canvasContainer.Controls.Add(canvasPanel);
            rightPanel.Controls.Add(canvasContainer, 0, 1);

            mainLayout.Controls.Add(rightPanel, 1, 0);
            this.Controls.Add(mainLayout);

            // Configurar temporizador de animación
            animationTimer = new System.Windows.Forms.Timer
            {
                Interval = 20 // ~50 FPS
            };
            animationTimer.Tick += AnimationTimer_Tick;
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
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 220, 230),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            return lbl;
        }

        private void BtnInstanciar_Click(object sender, EventArgs e)
        {
            double vel = (double)numVelocidad.Value;
            double ang = (double)numAngulo.Value;
            double grav = (double)numGravedad.Value;

            InstanciarObjeto(vel, ang, grav, true);
        }

        private void ActualizarUI()
        {
            if (currentProyectil == null) return;

            lblAlcance.Text = $"Alcance Máximo:\n{currentProyectil.CalcularAlcanceMaximo():F2} m";
            lblAltura.Text = $"Altura Máxima:\n{currentProyectil.CalcularAlturaMaxima():F2} m";
            lblTiempo.Text = $"Tiempo de Vuelo:\n{currentProyectil.CalcularTiempoVuelo():F2} s";

            if (string.IsNullOrEmpty(lastMethodCall))
            {
                txtCodigo.Text = currentProyectil.CodigoConstruccion;
            }
            else
            {
                txtCodigo.Text = $"{currentProyectil.CodigoConstruccion}\r\n\r\n// Llamada a método (Void):\r\n{lastMethodCall}";
            }
        }

        private void InstanciarObjeto(double vel, double ang, double grav, bool guardarEnHistorial)
        {
            try
            {
                // Constructor del objeto del dominio
                currentProyectil = new Proyectil(vel, ang, grav);
                lastMethodCall = "";

                // Actualizar interfaz con las propiedades del objeto recién creado
                ActualizarUI();

                if (guardarEnHistorial)
                {
                    MainForm.HistorialObjetos.Add(currentProyectil);
                }

                // Iniciar simulación visual automáticamente
                ReiniciarAnimacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al instanciar objeto de tipo Proyectil:\n{ex.Message}", "Excepción en Constructor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAnimar_Click(object sender, EventArgs e)
        {
            ReiniciarAnimacion();
        }

        private void ReiniciarAnimacion()
        {
            if (currentProyectil == null) return;
            animationTime = 0;
            isAnimating = true;
            animationTimer.Start();
            canvasPanel.Invalidate();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (currentProyectil == null) return;
            
            // Incrementar tiempo real de simulación
            animationTime += 0.05; // Ajustar factor de velocidad del simulador

            if (animationTime >= currentProyectil.CalcularTiempoVuelo())
            {
                animationTime = currentProyectil.CalcularTiempoVuelo();
                animationTimer.Stop();
                isAnimating = false;
            }

            canvasPanel.Invalidate();
        }

        private void CanvasPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (currentProyectil == null) return;

            // Límites del dibujo
            int w = canvasPanel.Width;
            int h = canvasPanel.Height;

            // Márgenes del gráfico
            int margin = 40;
            int graphWidth = w - (margin * 2);
            int graphHeight = h - (margin * 2);

            // Obtener límites físicos del proyectil
            double rMax = currentProyectil.CalcularAlcanceMaximo();
            double hMax = currentProyectil.CalcularAlturaMaxima();

            // Evitar división por cero
            if (rMax <= 0) rMax = 1;
            if (hMax <= 0) hMax = 1;

            // Factores de escala físicos a píxeles
            // Queremos mantener proporciones relativas aproximadas
            double maxFisico = Math.Max(rMax, hMax * 2); // Ajuste de aspecto
            double scaleX = graphWidth / maxFisico;
            double scaleY = graphHeight / (maxFisico / 2.0);

            // Si es plano, ajustar escalas fijas
            if (rMax < 0.1) { scaleX = 1; scaleY = 1; }

            // Función helper para transformar física (x, y) a coordenadas de control (px, py)
            PointF FisicoAPixel(double fx, double fy)
            {
                float px = (float)(margin + (fx * scaleX));
                float py = (float)(h - margin - (fy * scaleY));
                return new PointF(px, py);
            }

            // 1. Dibujar Rejilla y Ejes de coordenadas
            using (Pen gridPen = new Pen(Color.FromArgb(30, 30, 45), 1))
            {
                // Líneas horizontales de guía
                for (int i = 0; i <= 4; i++)
                {
                    float yVal = h - margin - (graphHeight / 4f * i);
                    g.DrawLine(gridPen, margin, yVal, w - margin, yVal);
                    // Leyenda vertical
                    double valFisicoY = (maxFisico / 2.0) / 4.0 * i;
                    g.DrawString($"{valFisicoY:F1}m", this.Font, Brushes.Gray, 5, yVal - 7);
                }

                // Líneas verticales de guía
                for (int i = 0; i <= 5; i++)
                {
                    float xVal = margin + (graphWidth / 5f * i);
                    g.DrawLine(gridPen, xVal, margin, xVal, h - margin);
                    // Leyenda horizontal
                    double valFisicoX = maxFisico / 5.0 * i;
                    g.DrawString($"{valFisicoX:F1}m", this.Font, Brushes.Gray, xVal - 15, h - margin + 5);
                }
            }

            // Dibujar Eje principal
            using (Pen axisPen = new Pen(Color.FromArgb(70, 70, 90), 2))
            {
                g.DrawLine(axisPen, margin, h - margin, w - margin, h - margin); // X
                g.DrawLine(axisPen, margin, margin, margin, h - margin); // Y
            }

            // 2. Dibujar la curva completa de la trayectoria planeada
            var trayectoria = currentProyectil.CalcularTrayectoria();
            if (trayectoria.Count > 1)
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    PointF ptInicio = FisicoAPixel(trayectoria[0].X, trayectoria[0].Y);
                    path.StartFigure();

                    for (int i = 1; i < trayectoria.Count; i++)
                    {
                        PointF pt = FisicoAPixel(trayectoria[i].X, trayectoria[i].Y);
                        path.AddLine(ptInicio, pt);
                        ptInicio = pt;
                    }

                    using (Pen trajectoryPen = new Pen(Color.FromArgb(80, 80, 110), 1.5F))
                    {
                        trajectoryPen.DashStyle = DashStyle.Dash;
                        g.DrawPath(trajectoryPen, path);
                    }
                }
            }

            // 3. Dibujar punto de altura máxima
            PointF ptHMax = FisicoAPixel(rMax / 2.0, hMax);
            g.FillEllipse(Brushes.Orange, ptHMax.X - 4, ptHMax.Y - 4, 8, 8);
            g.DrawString($"H. Máx: {hMax:F2}m", this.Font, Brushes.Orange, ptHMax.X - 40, ptHMax.Y - 20);

            // 4. Dibujar la bala en su posición actual (animación)
            if (isAnimating || animationTime > 0)
            {
                var posActual = currentProyectil.ObtenerPosicionEnTiempo(animationTime);
                PointF ptActual = FisicoAPixel(posActual.X, posActual.Y);

                // Trayectoria recorrida hasta el momento
                if (animationTime > 0)
                {
                    int resolucionRecorrida = (int)(100 * (animationTime / currentProyectil.CalcularTiempoVuelo()));
                    if (resolucionRecorrida > 0)
                    {
                        using (GraphicsPath trailPath = new GraphicsPath())
                        {
                            PointF ptTrailInicio = FisicoAPixel(0, 0);
                            trailPath.StartFigure();

                            double dt = animationTime / resolucionRecorrida;
                            for (int i = 1; i <= resolucionRecorrida; i++)
                            {
                                var trailPos = currentProyectil.ObtenerPosicionEnTiempo(dt * i);
                                PointF ptTrail = FisicoAPixel(trailPos.X, trailPos.Y);
                                trailPath.AddLine(ptTrailInicio, ptTrail);
                                ptTrailInicio = ptTrail;
                            }

                            using (Pen trailPen = new Pen(Color.FromArgb(0, 180, 255), 2.5F))
                            {
                                g.DrawPath(trailPen, trailPath);
                            }
                        }
                    }
                }

                // Dibujar proyectil (Círculo neón brillante)
                g.FillEllipse(Brushes.White, ptActual.X - 6, ptActual.Y - 6, 12, 12);
                using (Pen outerPen = new Pen(Color.FromArgb(0, 180, 255), 2))
                {
                    g.DrawEllipse(outerPen, ptActual.X - 8, ptActual.Y - 8, 16, 16);
                }

                // Mostrar datos en tiempo real de la animación
                string infoAnim = $"t = {animationTime:F2}s\nx = {posActual.X:F1}m\ny = {posActual.Y:F1}m";
                g.DrawString(infoAnim, this.Font, Brushes.LightCyan, ptActual.X + 15, ptActual.Y - 20);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
