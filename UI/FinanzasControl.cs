using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ClasesMultiasignaturaApp.Models;

namespace ClasesMultiasignaturaApp.UI
{
    public class FinanzasControl : UserControl
    {
        private InteresCompuesto currentInversion;

        // Controles de entrada
        private NumericUpDown numCapital;
        private NumericUpDown numTasa;
        private ComboBox cmbPeriodos;
        private NumericUpDown numAnios;
        private ModernButton btnInstanciar;

        // Controles de salida
        private TextBox txtCodigo;
        private Label lblMontoFinal;
        private Label lblInteresGanado;
        private Label lblRendimientoEfectivo;
        private Panel canvasPanel;

        // Controles para simular métodos void
        private NumericUpDown numNuevaTasa;
        private string lastMethodCall = "";

        public FinanzasControl()
        {
            InitializeComponent();
            
            // Instanciar inversión inicial
            cmbPeriodos.SelectedIndex = 3; // Mensual
            InstanciarObjeto(10000, 8.0, 12, 10, false);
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

            // Capital Inicial
            leftPanel.Controls.Add(CreateInputLabel("Capital Inicial ($):"));
            numCapital = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 10000000,
                Value = 10000,
                DecimalPlaces = 2,
                Width = 260,
                ThousandsSeparator = true,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numCapital);

            // Tasa de Interés Anual
            leftPanel.Controls.Add(CreateInputLabel("Tasa de Interés Anual (%):"));
            numTasa = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 200,
                Value = 8,
                DecimalPlaces = 2,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numTasa);

            // Frecuencia de capitalización
            leftPanel.Controls.Add(CreateInputLabel("Frecuencia de Capitalización:"));
            cmbPeriodos = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbPeriodos.Items.Add("Anual (1 vez al año)");
            cmbPeriodos.Items.Add("Semestral (2 veces al año)");
            cmbPeriodos.Items.Add("Trimestral (4 veces al año)");
            cmbPeriodos.Items.Add("Mensual (12 veces al año)");
            cmbPeriodos.Items.Add("Diario (365 veces al año)");
            leftPanel.Controls.Add(cmbPeriodos);

            // Plazo en Años
            leftPanel.Controls.Add(CreateInputLabel("Plazo en Años (Plazo):"));
            numAnios = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 40,
                Value = 10,
                Width = 260,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            leftPanel.Controls.Add(numAnios);

            // Botón Instanciar
            btnInstanciar = new ModernButton
            {
                Text = "🏗️ Construir Inversión",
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

            // Método: ModificarTasa
            leftPanel.Controls.Add(CreateInputLabel("Nueva Tasa (%):"));
            
            Panel rateMethodPanel = new Panel { Width = 260, Height = 35, Margin = new Padding(0, 2, 0, 2) };
            numNuevaTasa = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 200,
                Value = 12M, // Tasa de ejemplo
                DecimalPlaces = 2,
                Width = 90,
                Location = new Point(0, 3),
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            ModernButton btnModificarTasa = new ModernButton
            {
                Text = "ModificarTasa(rate)",
                Width = 160,
                Height = 28,
                Location = new Point(100, 1),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnModificarTasa.Click += (s, e) => {
                if (currentInversion == null) return;
                double rate = (double)numNuevaTasa.Value;
                try {
                    currentInversion.ModificarTasa(rate);
                    lastMethodCall = $"inversion.ModificarTasa({rate:F2}); // Modifica la tasa en memoria";
                    ActualizarUI();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al modificar tasa");
                }
            };
            rateMethodPanel.Controls.Add(numNuevaTasa);
            rateMethodPanel.Controls.Add(btnModificarTasa);
            leftPanel.Controls.Add(rateMethodPanel);

            // Método: ResetearInversion
            ModernButton btnResetearInversion = new ModernButton
            {
                Text = "ResetearInversion()",
                Width = 260,
                Height = 28,
                Margin = new Padding(0, 5, 0, 10),
                NormalColor = Color.FromArgb(45, 45, 60),
                HoverColor = Color.FromArgb(60, 60, 80),
                PressedColor = Color.FromArgb(30, 30, 45),
                AccentColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Consolas", 8F, FontStyle.Bold)
            };
            btnResetearInversion.Click += (s, e) => {
                if (currentInversion == null) return;
                try {
                    currentInversion.ResetearInversion();
                    lastMethodCall = "inversion.ResetearInversion(); // Restablece $1000 a 5.0% por 5 años";
                    ActualizarUI();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message, "Error al resetear inversión");
                }
            };
            leftPanel.Controls.Add(btnResetearInversion);

            // Explicación de la clase
            Label lblExplicacion = new Label
            {
                Text = "📝 Clase InteresCompuesto:\n" +
                       "Representa inversiones financieras. Mediante métodos void (como ModificarTasa) mutamos el interés del objeto " +
                       "y vemos reflejado instantáneamente el cambio de la proyección exponencial en el gráfico de barras apiladas.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, 140, 150),
                Width = 260,
                Height = 100,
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
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(10)
            };
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            resultsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            lblMontoFinal = CreateResultLabel("Capital Final Acumulado:", "$0.00");
            lblInteresGanado = CreateResultLabel("Intereses Totales Ganados:", "$0.00");
            lblRendimientoEfectivo = CreateResultLabel("Rendimiento Total (%):", "0.00%");

            resultsLayout.Controls.Add(lblMontoFinal, 0, 0);
            resultsLayout.Controls.Add(lblInteresGanado, 1, 0);
            resultsLayout.Controls.Add(lblRendimientoEfectivo, 2, 0);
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
            double principal = (double)numCapital.Value;
            double rate = (double)numTasa.Value;
            int years = (int)numAnios.Value;

            int periods = cmbPeriodos.SelectedIndex switch
            {
                0 => 1,    // Anual
                1 => 2,    // Semestral
                2 => 4,    // Trimestral
                3 => 12,   // Mensual
                4 => 365,  // Diario
                _ => 1
            };

            InstanciarObjeto(principal, rate, periods, years, true);
        }

        private void ActualizarUI()
        {
            if (currentInversion == null) return;

            // Actualizar interfaz con cálculos
            double principal = currentInversion.CapitalInicial;
            double finalAmount = currentInversion.CalcularMontoFinal();
            double interestEarned = currentInversion.CalcularInteresGanado();
            double totalYield = principal > 0 ? (interestEarned / principal) * 100.0 : 0.0;

            lblMontoFinal.Text = $"Capital Final Acumulado:\n${finalAmount:N2}";
            lblInteresGanado.Text = $"Intereses Totales Ganados:\n${interestEarned:N2}";
            lblRendimientoEfectivo.Text = $"Rendimiento Total (%):\n+{totalYield:F2}%";

            if (string.IsNullOrEmpty(lastMethodCall))
            {
                txtCodigo.Text = currentInversion.CodigoConstruccion;
            }
            else
            {
                txtCodigo.Text = $"{currentInversion.CodigoConstruccion}\r\n\r\n// Llamada a método (Void):\r\n{lastMethodCall}";
            }

            // Sincronizar controles numéricos
            if (!numCapital.Focused) numCapital.Value = (decimal)currentInversion.CapitalInicial;
            if (!numTasa.Focused) numTasa.Value = (decimal)currentInversion.TasaInteresAnual;
            if (!numAnios.Focused) numAnios.Value = (decimal)currentInversion.Anios;

            canvasPanel.Invalidate();
        }

        private void InstanciarObjeto(double principal, double rate, int periods, int years, bool guardarEnHistorial)
        {
            try
            {
                // Instanciar clase de interés compuesto
                currentInversion = new InteresCompuesto(principal, rate, periods, years);
                lastMethodCall = "";

                // Guardar en el historial central
                if (guardarEnHistorial)
                {
                    MainForm.HistorialObjetos.Add(currentInversion);
                }

                // Actualizar interfaz con cálculos
                ActualizarUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al instanciar objeto de tipo InteresCompuesto:\n{ex.Message}", "Excepción en Constructor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CanvasPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (currentInversion == null) return;

            int w = canvasPanel.Width;
            int h = canvasPanel.Height;
            if (w <= 0 || h <= 0) return;

            // Obtener el historial año a año
            var crecimiento = currentInversion.ObtenerCrecimientoAnual();
            int totalAnios = currentInversion.Anios;

            // Márgenes del gráfico
            int marginLeft = 60;
            int marginRight = 20;
            int marginTop = 30;
            int marginBottom = 40;
            int graphWidth = w - marginLeft - marginRight;
            int graphHeight = h - marginTop - marginBottom;

            // Encontrar el valor máximo para el eje Y
            double valMaxY = currentInversion.CalcularMontoFinal();
            if (valMaxY <= 0) valMaxY = 1;

            // Dibujar rejilla horizontal del eje Y
            using (Pen gridPen = new Pen(Color.FromArgb(28, 28, 38), 1))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float yVal = h - marginBottom - (graphHeight / 4f * i);
                    g.DrawLine(gridPen, marginLeft, yVal, w - marginRight, yVal);
                    // Leyenda del eje Y
                    double valFisicoY = valMaxY / 4.0 * i;
                    g.DrawString($"${valFisicoY:N0}", this.Font, Brushes.Gray, 5, yVal - 7);
                }
            }

            // Dibujar los ejes principales
            using (Pen axisPen = new Pen(Color.FromArgb(70, 70, 90), 2))
            {
                g.DrawLine(axisPen, marginLeft, h - marginBottom, w - marginRight, h - marginBottom); // Eje X
                g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, h - marginBottom); // Eje Y
            }

            // Calcular anchura de cada barra
            int numBars = crecimiento.Count;
            float barSpace = 5f; // Espaciado entre barras
            float totalBarSpaceWidth = graphWidth - (barSpace * (numBars + 1));
            float barWidth = totalBarSpaceWidth / numBars;

            // Dibujar barras apiladas (Capital Inicial en azul oscuro, Interés ganado en cian neón)
            using (SolidBrush principalBrush = new SolidBrush(Color.FromArgb(0, 100, 180))) // Azul
            using (SolidBrush interestBrush = new SolidBrush(Color.FromArgb(0, 210, 120)))  // Verde/Cian
            {
                for (int i = 0; i < crecimiento.Count; i++)
                {
                    var data = crecimiento[i];
                    
                    // Altura total de la barra
                    float totalBarHeight = (float)((data.Saldo / valMaxY) * graphHeight);
                    // Altura correspondiente al capital principal inicial
                    float principalBarHeight = (float)((currentInversion.CapitalInicial / valMaxY) * graphHeight);
                    // Altura correspondiente al interés acumulado
                    float interestBarHeight = totalBarHeight - principalBarHeight;

                    // Posiciones del rectángulo de dibujo
                    float bx = marginLeft + barSpace + (i * (barWidth + barSpace));
                    float byFinal = h - marginBottom - totalBarHeight;
                    float byPrincipal = h - marginBottom - principalBarHeight;

                    // 1. Dibujar barra de capital inicial (azul)
                    g.FillRectangle(principalBrush, bx, byPrincipal, barWidth, principalBarHeight);

                    // 2. Dibujar barra de interés ganado (cian/verde neón) encima del capital inicial
                    if (interestBarHeight > 0.5)
                    {
                        g.FillRectangle(interestBrush, bx, byFinal, barWidth, interestBarHeight);
                    }

                    // Borde fino decorativo de la barra acumulada
                    using (Pen outlinePen = new Pen(Color.FromArgb(40, 40, 50), 1))
                    {
                        g.DrawRectangle(outlinePen, bx, byFinal, barWidth, totalBarHeight);
                    }

                    // Leyenda del eje X (Años)
                    // Para evitar saturación visual si hay muchos años, pintar de 2 en 2 o 5 en 5
                    int factorFiltro = totalAnios > 25 ? 5 : (totalAnios > 12 ? 2 : 1);
                    if (data.Anio % factorFiltro == 0)
                    {
                        g.DrawString($"Año {data.Anio}", this.Font, Brushes.DarkGray, bx + (barWidth / 2f) - 15, h - marginBottom + 8);
                    }
                }
            }

            // Dibujar leyenda del gráfico (Legend)
            float legendX = w - 180;
            float legendY = marginTop - 20;

            g.FillRectangle(Brushes.Blue, legendX, legendY, 15, 10);
            g.DrawString("Capital Inicial", this.Font, Brushes.LightGray, legendX + 20, legendY - 2);

            g.FillRectangle(Brushes.SpringGreen, legendX, legendY + 15, 15, 10);
            g.DrawString("Interés Acumulado", this.Font, Brushes.LightGray, legendX + 20, legendY + 13);
        }
    }
}
