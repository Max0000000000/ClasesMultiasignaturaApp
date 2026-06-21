using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ClasesMultiasignaturaApp.Models;

namespace ClasesMultiasignaturaApp.UI
{
    public class GeometriaControl : UserControl
    {
        private Triangulo currentTriangulo;

        // Controles de entrada
        private NumericUpDown numLadoA;
        private NumericUpDown numLadoB;
        private NumericUpDown numLadoC;
        private ModernButton btnInstanciar;

        // Controles de salida
        private TextBox txtCodigo;
        private Label lblArea;
        private Label lblPerimetro;
        private Label lblTipo;
        private Label lblAngulos;
        private Panel canvasPanel;

        // Controles para simular métodos void
        private NumericUpDown numFactorEscala;
        private string lastMethodCall = "";

        public GeometriaControl()
        {
            InitializeComponent();
            
            // Instanciar un triángulo inicial válido
            InstanciarObjeto(6, 8, 10, false); // Triángulo rectángulo 3-4-5 escalado x2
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
                Text = "Atributos del Triángulo",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 255),
                Width = 260,
                Height = 25
            };
            leftPanel.Controls.Add(lblInputTitle);

            // Lado A
            leftPanel.Controls.Add(CreateInputLabel("Longitud Lado A:"));
            numLadoA = new NumericUpDown
            {
                Minimum = 0.1M,
                Maximum = 500,
                Value = 6.0M,
                DecimalPlaces = 1,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numLadoA);

            // Lado B
            leftPanel.Controls.Add(CreateInputLabel("Longitud Lado B:"));
            numLadoB = new NumericUpDown
            {
                Minimum = 0.1M,
                Maximum = 500,
                Value = 8.0M,
                DecimalPlaces = 1,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numLadoB);

            // Lado C
            leftPanel.Controls.Add(CreateInputLabel("Longitud Lado C:"));
            numLadoC = new NumericUpDown
            {
                Minimum = 0.1M,
                Maximum = 500,
                Value = 10.0M,
                DecimalPlaces = 1,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numLadoC);

            // Botón Instanciar
            btnInstanciar = new ModernButton
            {
                Text = "🏗️ Construir Triángulo",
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

            // Visualizador de código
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

            // Método: Escalar
            leftPanel.Controls.Add(CreateInputLabel("Factor de Escala:"));
            
            Panel scaleMethodPanel = new Panel { Width = 260, Height = 35, Margin = new Padding(0, 2, 0, 2) };
            numFactorEscala = new NumericUpDown
            {
                Minimum = 0.1M,
                Maximum = 10,
                Value = 1.5M,
                DecimalPlaces = 1,
                Width = 90,
                Location = new Point(0, 3),
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            ModernButton btnEscalar = new ModernButton
            {
                Text = "Escalar(factor)",
                Width = 160,
                Height = 28,
                Location = new Point(100, 1),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnEscalar.Click += (s, e) => {
                if (currentTriangulo == null) return;
                double factor = (double)numFactorEscala.Value;
                try {
                    currentTriangulo.Escalar(factor);
                    lastMethodCall = $"triangulo.Escalar({factor:F1}); // Escala los 3 lados";
                    ActualizarUI();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al escalar triángulo");
                }
            };
            scaleMethodPanel.Controls.Add(numFactorEscala);
            scaleMethodPanel.Controls.Add(btnEscalar);
            leftPanel.Controls.Add(scaleMethodPanel);

            // Método: ResetearAEscalenodePrueba
            ModernButton btnResetearEscaleno = new ModernButton
            {
                Text = "ResetearAEscalenodePrueba()",
                Width = 260,
                Height = 28,
                Margin = new Padding(0, 5, 0, 10),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnResetearEscaleno.Click += (s, e) => {
                if (currentTriangulo == null) return;
                try {
                    currentTriangulo.ResetearAEscalenodePrueba();
                    lastMethodCall = "triangulo.ResetearAEscalenodePrueba(); // Establece lados a 3, 4, 5";
                    ActualizarUI();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al resetear triángulo");
                }
            };
            leftPanel.Controls.Add(btnResetearEscaleno);

            // Explicación de la clase
            Label lblExplicacion = new Label
            {
                Text = "📝 Clase Triangulo:\n" +
                       "El constructor valida la desigualdad triangular. Al invocar los métodos void (como Escalar o Resetear), " +
                       "mutas directamente las longitudes de los lados en memoria, lo que redibuja instantáneamente el triángulo " +
                       "y actualiza el cálculo de área y ángulos sin requerir reinstanciación.",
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
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(10)
            };
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            lblPerimetro = CreateResultLabel("Perímetro:", "0.0 m");
            lblArea = CreateResultLabel("Área (Herón):", "0.00");
            lblTipo = CreateResultLabel("Clasificación:", "Escaleno");
            lblAngulos = CreateResultLabel("Ángulos Internos:", "A=0°, B=0°, C=0°");

            resultsLayout.Controls.Add(lblPerimetro, 0, 0);
            resultsLayout.Controls.Add(lblArea, 1, 0);
            resultsLayout.Controls.Add(lblTipo, 2, 0);
            resultsLayout.Controls.Add(lblAngulos, 3, 0);
            resultsPanel.Controls.Add(resultsLayout);

            rightPanel.Controls.Add(resultsPanel, 0, 0);

            // Canvas Gráfico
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

        private void BtnInstanciar_Click(object sender, EventArgs e)
        {
            double a = (double)numLadoA.Value;
            double b = (double)numLadoB.Value;
            double c = (double)numLadoC.Value;

            InstanciarObjeto(a, b, c, true);
        }

        private void ActualizarUI()
        {
            if (currentTriangulo == null) return;

            // Actualizar UI con cálculos del objeto
            lblPerimetro.Text = $"Perímetro:\n{currentTriangulo.CalcularPerimetro():F1} unidades";
            lblArea.Text = $"Área (Herón):\n{currentTriangulo.CalcularArea():F2} u²";
            lblTipo.Text = $"Clasificación:\n{currentTriangulo.ObtenerTipo()}";
            
            var angulos = currentTriangulo.CalcularAngulos();
            lblAngulos.Text = $"Ángulos Internos:\nA={angulos.AnguloA:F0}°, B={angulos.AnguloB:F0}°, C={angulos.AnguloC:F0}°";

            if (string.IsNullOrEmpty(lastMethodCall))
            {
                txtCodigo.Text = currentTriangulo.CodigoConstruccion;
            }
            else
            {
                txtCodigo.Text = $"{currentTriangulo.CodigoConstruccion}\r\n\r\n// Llamada a método (Void):\r\n{lastMethodCall}";
            }

            // Sincronizar inputs numéricos si no son enfocados por el usuario
            if (!numLadoA.Focused) numLadoA.Value = (decimal)currentTriangulo.LadoA;
            if (!numLadoB.Focused) numLadoB.Value = (decimal)currentTriangulo.LadoB;
            if (!numLadoC.Focused) numLadoC.Value = (decimal)currentTriangulo.LadoC;

            canvasPanel.Invalidate();
        }

        private void InstanciarObjeto(double a, double b, double c, bool guardarEnHistorial)
        {
            try
            {
                // Instanciar triángulo real
                currentTriangulo = new Triangulo(a, b, c);
                lastMethodCall = "";

                // Guardar en el historial
                if (guardarEnHistorial)
                {
                    MainForm.HistorialObjetos.Add(currentTriangulo);
                }

                // Actualizar UI
                ActualizarUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de Construcción de Objeto:\n{ex.Message}", "Excepción en Constructor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CanvasPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (currentTriangulo == null) return;

            int w = canvasPanel.Width;
            int h = canvasPanel.Height;
            if (w <= 0 || h <= 0) return;

            double a = currentTriangulo.LadoA;
            double b = currentTriangulo.LadoB;
            double c = currentTriangulo.LadoC;

            // Calcular coordenadas locales usando Ley de Cosenos
            // Ubicamos el vértice A en (0,0)
            // Ubicamos el vértice B en (c,0)
            // Calculamos el vértice C en (xc, yc)
            double cosA = (b * b + c * c - a * a) / (2.0 * b * c);
            double anguloARadianes = Math.Acos(cosA);
            double xc = b * Math.Cos(anguloARadianes);
            double yc = b * Math.Sin(anguloARadianes);

            // Bounding box física
            double minX = Math.Min(0, Math.Min(c, xc));
            double maxX = Math.Max(0, Math.Max(c, xc));
            double minY = Math.Min(0, yc);
            double maxY = Math.Max(0, yc);

            double triWidth = maxX - minX;
            double triHeight = maxY - minY;

            // Evitar divisiones por cero
            if (triWidth <= 0) triWidth = 1;
            if (triHeight <= 0) triHeight = 1;

            // Calcular escala para encajar en el panel (con 25% de margen)
            float margin = 40;
            float graphWidth = w - (margin * 2);
            float graphHeight = h - (margin * 2);

            float scale = Math.Min(graphWidth / (float)triWidth, graphHeight / (float)triHeight);

            // Función para escalar y centrar coordenadas físicas a píxeles
            // Queremos que el triángulo aparezca centrado e invertido en Y (ya que Y va hacia abajo en el control)
            PointF Transformar(double fx, double fy)
            {
                // Centrar horizontalmente
                float px = margin + (float)((fx - minX) * scale) + (graphWidth - (float)triWidth * scale) / 2f;
                // Centrar verticalmente e invertir Y
                float py = h - margin - (float)((fy - minY) * scale) - (graphHeight - (float)triHeight * scale) / 2f;
                return new PointF(px, py);
            }

            // Puntos transformados
            PointF pA = Transformar(0, 0); // Vértice Opuesto a Lado A -> Vértice A (conecta b y c)
            PointF pB = Transformar(c, 0); // Vértice Opuesto a Lado B -> Vértice B (conecta a y c)
            PointF pC = Transformar(xc, yc); // Vértice Opuesto a Lado C -> Vértice C (conecta a y b)

            // Dibujar rejilla decorativa
            using (Pen gridPen = new Pen(Color.FromArgb(24, 24, 34), 1))
            {
                for (int i = 0; i < w; i += 30)
                    g.DrawLine(gridPen, i, 0, i, h);
                for (int i = 0; i < h; i += 30)
                    g.DrawLine(gridPen, 0, i, w, i);
            }

            // Dibujar relleno del triángulo con gradiente de transparencia
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(new PointF[] { pA, pB, pC });
                using (PathGradientBrush pgb = new PathGradientBrush(path))
                {
                    pgb.CenterPoint = new PointF((pA.X + pB.X + pC.X) / 3f, (pA.Y + pB.Y + pC.Y) / 3f);
                    pgb.CenterColor = Color.FromArgb(80, 0, 180, 255);
                    pgb.SurroundColors = new Color[] { Color.FromArgb(10, 0, 180, 255), Color.FromArgb(10, 0, 180, 255), Color.FromArgb(10, 0, 180, 255) };
                    g.FillPath(pgb, path);
                }

                // Dibujar bordes (azul neón brillante)
                using (Pen borderPen = new Pen(Color.FromArgb(0, 180, 255), 2.5f))
                {
                    borderPen.LineJoin = LineJoin.Round;
                    g.DrawPath(borderPen, path);
                }
            }

            // Dibujar vértices (círculos blancos)
            g.FillEllipse(Brushes.White, pA.X - 5, pA.Y - 5, 10, 10);
            g.FillEllipse(Brushes.White, pB.X - 5, pB.Y - 5, 10, 10);
            g.FillEllipse(Brushes.White, pC.X - 5, pC.Y - 5, 10, 10);

            // Obtener los ángulos para las etiquetas
            var angulos = currentTriangulo.CalcularAngulos();

            // Dibujar leyendas de vértices y ángulos
            g.DrawString($"A ({angulos.AnguloA:F0}°)", this.Font, Brushes.LightGray, pA.X - 35, pA.Y + 10);
            g.DrawString($"B ({angulos.AnguloB:F0}°)", this.Font, Brushes.LightGray, pB.X + 5, pB.Y + 10);
            g.DrawString($"C ({angulos.AnguloC:F0}°)", this.Font, Brushes.LightGray, pC.X - 20, pC.Y - 20);

            // Dibujar etiquetas de los lados en el punto medio de cada segmento
            PointF Medio(PointF p1, PointF p2) => new PointF((p1.X + p2.X) / 2f, (p1.Y + p2.Y) / 2f);
            
            PointF mAB = Medio(pA, pB); // Lado c (base)
            PointF mBC = Medio(pB, pC); // Lado a
            PointF mCA = Medio(pC, pA); // Lado b

            using (Font fontLados = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                g.DrawString($"c = {c:F1}", fontLados, Brushes.Gold, mAB.X - 20, mAB.Y + 5);
                g.DrawString($"a = {a:F1}", fontLados, Brushes.Gold, mBC.X + 8, mBC.Y - 8);
                g.DrawString($"b = {b:F1}", fontLados, Brushes.Gold, mCA.X - 45, mCA.Y - 8);
            }
        }
    }
}
