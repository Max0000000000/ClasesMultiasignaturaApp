using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClasesMultiasignaturaApp.UI
{
    public class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(16, 16, 22);

            // Título general del control
            Label welcomeLabel = new Label
            {
                Text = "¡Bienvenido al Entorno de Aprendizaje de POO!",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 255),
                Location = new Point(10, 10),
                Size = new Size(600, 30),
                AutoSize = true
            };

            Label descLabel = new Label
            {
                Text = "El paradigma de Programación Orientada a Objetos (POO) nos permite modelar problemas de la vida real " +
                       "(y de tus asignaturas escolares) en forma de código reusable. Explora los 4 conceptos clave aquí abajo:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 180, 200),
                Location = new Point(10, 45),
                Size = new Size(800, 40),
                FlatStyle = FlatStyle.Flat
            };

            // Layout de rejilla 3x2 para las tarjetas de conceptos (3 filas, 2 columnas)
            TableLayoutPanel gridLayout = new TableLayoutPanel
            {
                Location = new Point(10, 95),
                Size = new Size(820, 460),
                ColumnCount = 2,
                RowCount = 3,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            // Agregar las 6 tarjetas
            gridLayout.Controls.Add(CreateConceptCard("🏷️ CLASE", 
                "Es una plantilla o molde que define la estructura y el comportamiento común de los objetos de un tipo.\n\n" +
                "Ejemplo en código C#:\n" +
                "public class Proyectil {\n" +
                "    // Atributos y Métodos\n" +
                "}", Color.FromArgb(0, 180, 255)), 0, 0);

            gridLayout.Controls.Add(CreateConceptCard("🔧 ATRIBUTOS (ESTADO)", 
                "Son las características o propiedades de la clase que almacenan el estado de cada objeto creado.\n\n" +
                "Ejemplo en código C#:\n" +
                "public double VelocidadInicial { get; private set; }\n" +
                "public double Gravedad { get; private set; }", Color.FromArgb(0, 230, 120)), 1, 0);

            gridLayout.Controls.Add(CreateConceptCard("🏗️ CONSTRUCTOR", 
                "Es un método especial que se ejecuta automáticamente al instanciar un objeto. Su función es inicializar los atributos con valores válidos.\n\n" +
                "Ejemplo en código C#:\n" +
                "public Proyectil(double v, double g) {\n" +
                "    VelocidadInicial = v; Gravedad = g;\n" +
                "}", Color.FromArgb(255, 170, 0)), 0, 1);

            gridLayout.Controls.Add(CreateConceptCard("💎 OBJETO / INSTANCIA", 
                "Es el elemento concreto creado en memoria a partir de la clase. Tiene sus propios valores para los atributos.\n\n" +
                "Ejemplo en código C#:\n" +
                "Proyectil bala = new Proyectil(30, 9.81);\n" +
                "// 'bala' es el objeto físico en memoria.", Color.FromArgb(220, 80, 255)), 1, 1);

            gridLayout.Controls.Add(CreateConceptCard("🔄 MÉTODOS CON RETORNO", 
                "Calculan y devuelven un valor. Pueden requerir parámetros de entrada o no (vacíos de parámetros).\n\n" +
                "Ejemplos en código C#:\n" +
                "public double CalcularTiempoVuelo() => ...; // Sin parámetros\n" +
                "public (double, double) ObtenerPosicionEnTiempo(double t) => ...; // Con parámetros", Color.FromArgb(0, 200, 230)), 0, 2);

            gridLayout.Controls.Add(CreateConceptCard("🛑 MÉTODOS VACÍOS (VOID)", 
                "No regresan ningún valor. Su propósito principal es modificar el estado interno del objeto en tiempo de ejecución.\n\n" +
                "Ejemplos en código C#:\n" +
                "public void ResetearGravedad(); // Sin parámetros\n" +
                "public void CambiarGravedad(double g); // Con parámetros", Color.FromArgb(255, 80, 80)), 1, 2);

            // Caja inferior informativa
            ModernPanel tipPanel = new ModernPanel
            {
                Location = new Point(10, 565),
                Size = new Size(820, 75),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = Color.FromArgb(24, 24, 34),
                BorderColor = Color.FromArgb(0, 180, 255)
            };

            Label tipText = new Label
            {
                Text = "💡 Consejo de POO: En las pestañas de Física, Química, Geometría o Finanzas, puedes construir tus objetos " +
                       "y llamar dinámicamente a sus métodos. Observa cómo los métodos con retorno te dan resultados instantáneos y los " +
                       "métodos void (vacíos) alteran permanentemente el estado interno de tu objeto.",
                Font = new Font("Segoe UI", 9.0F, FontStyle.Italic),
                ForeColor = Color.FromArgb(200, 220, 255),
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                TextAlign = ContentAlignment.MiddleLeft
            };
            tipPanel.Controls.Add(tipText);

            this.Controls.Add(tipPanel);
            this.Controls.Add(gridLayout);
            this.Controls.Add(descLabel);
            this.Controls.Add(welcomeLabel);
        }

        private Control CreateConceptCard(string title, string content, Color accentColor)
        {
            ModernPanel panel = new ModernPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                FillColor = Color.FromArgb(24, 24, 34),
                BorderColor = Color.FromArgb(40, 40, 50)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = accentColor,
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 5, 15, 0)
            };

            Label contentLabel = new Label
            {
                Text = content,
                Font = new Font("Consolas", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 200, 220),
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 5, 15, 15),
                TextAlign = ContentAlignment.TopLeft
            };

            panel.Controls.Add(contentLabel);
            panel.Controls.Add(titleLabel);

            return panel;
        }
    }
}
