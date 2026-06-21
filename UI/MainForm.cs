using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ClasesMultiasignaturaApp.Models;

namespace ClasesMultiasignaturaApp.UI
{
    public class MainForm : Form
    {
        // Registro polimórfico de objetos en memoria
        public static List<IObjetoInstanciable> HistorialObjetos { get; } = new List<IObjetoInstanciable>();

        // Componentes visuales
        private Panel sidebarPanel;
        private Panel headerPanel;
        private Panel contentPanel;

        private Label titleLabel;
        private Label subtitleLabel;

        // Botones de la barra lateral
        private Button btnDashboard;
        private Button btnFisica;
        private Button btnQuimica;
        private Button btnGeometria;
        private Button btnFinanzas;
        private Button btnHistorial;
        private List<Button> sidebarButtons;

        // Controles de contenido (Lazy loaded o precargados)
        private DashboardControl dashboardControl;
        private FisicaControl fisicaControl;
        private QuimicaControl quimicaControl;
        private GeometriaControl geometriaControl;
        private FinanzasControl finanzasControl;
        private HistorialControl historialControl;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Configuración del formulario principal
            this.Text = "Simulador Educativo de POO - Clases y Objetos";
            this.Size = new Size(1200, 750);
            this.MinimumSize = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(16, 16, 22);
            this.ForeColor = Color.FromArgb(240, 240, 245);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // 1. Barra Lateral (Sidebar)
            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(24, 24, 34),
                Padding = new Padding(10)
            };

            // Logo del simulador
            Label logoLabel = new Label
            {
                Text = "SIMULADOR POO",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 255),
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label logoSubLabel = new Label
            {
                Text = "Modelado de Clases",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(140, 140, 160),
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel logoSeparator = new Panel
            {
                Dock = DockStyle.Top,
                Height = 2,
                BackColor = Color.FromArgb(40, 40, 55),
                Margin = new Padding(0, 5, 0, 15)
            };

            // Contenedor para botones del sidebar
            Panel buttonsContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 15, 0, 0)
            };

            // Crear botones de navegación
            btnDashboard = CreateSidebarButton("📚  Teoría de POO", 0);
            btnFisica = CreateSidebarButton("🚀  Física: Cinemática", 1);
            btnQuimica = CreateSidebarButton("🧪  Química: Gases", 2);
            btnGeometria = CreateSidebarButton("📐  Geometría: Triángulos", 3);
            btnFinanzas = CreateSidebarButton("💵  Finanzas: Interés", 4);
            btnHistorial = CreateSidebarButton("📜  Historial de Objetos", 5);

            sidebarButtons = new List<Button> 
            { 
                btnDashboard, btnFisica, btnQuimica, btnGeometria, btnFinanzas, btnHistorial 
            };

            foreach (var btn in sidebarButtons)
            {
                buttonsContainer.Controls.Add(btn);
                btn.BringToFront(); // Para mantener el orden de apilamiento correcto (Top docking)
            }

            // Etiqueta de pie de barra lateral
            Label footerLabel = new Label
            {
                Text = "C# .NET 8.0 • Windows Forms",
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 100, 120),
                Dock = DockStyle.Bottom,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter
            };

            sidebarPanel.Controls.Add(buttonsContainer);
            sidebarPanel.Controls.Add(logoSeparator);
            sidebarPanel.Controls.Add(logoSubLabel);
            sidebarPanel.Controls.Add(logoLabel);
            sidebarPanel.Controls.Add(footerLabel);

            // 2. Panel de Cabecera (Header)
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(20, 20, 28),
                Padding = new Padding(20, 10, 20, 10)
            };

            titleLabel = new Label
            {
                Text = "Título de la Asignatura",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(240, 240, 245),
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft
            };

            subtitleLabel = new Label
            {
                Text = "Descripción corta de los conceptos a observar en esta sección.",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(140, 140, 160),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(titleLabel);

            // 3. Panel de Contenido Principal
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(16, 16, 22),
                Padding = new Padding(20)
            };

            // Agregar controles a la ventana
            this.Controls.Add(contentPanel);
            this.Controls.Add(headerPanel);
            this.Controls.Add(sidebarPanel);

            // Eventos de botones
            btnDashboard.Click += (s, e) => NavigateToDashboard();
            btnFisica.Click += (s, e) => NavigateToFisica();
            btnQuimica.Click += (s, e) => NavigateToQuimica();
            btnGeometria.Click += (s, e) => NavigateToGeometria();
            btnFinanzas.Click += (s, e) => NavigateToFinanzas();
            btnHistorial.Click += (s, e) => NavigateToHistorial();

            // Instanciar controles de forma tardía
            dashboardControl = new DashboardControl();
            fisicaControl = new FisicaControl();
            quimicaControl = new QuimicaControl();
            geometriaControl = new GeometriaControl();
            finanzasControl = new FinanzasControl();
            historialControl = new HistorialControl();

            // Cargar Dashboard por defecto
            NavigateToDashboard();
        }

        private Button CreateSidebarButton(string text, int index)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(190, 190, 210),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 0, 5)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(32, 32, 45);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 20, 30);

            return btn;
        }

        private void SetActiveButton(Button activeBtn)
        {
            foreach (var btn in sidebarButtons)
            {
                if (btn == activeBtn)
                {
                    btn.BackColor = Color.FromArgb(40, 40, 60);
                    btn.ForeColor = Color.FromArgb(0, 180, 255);
                }
                else
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(190, 190, 210);
                }
            }
        }

        private void ShowControl(UserControl control)
        {
            contentPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(control);
        }

        public void NavigateToDashboard()
        {
            SetActiveButton(btnDashboard);
            titleLabel.Text = "Conceptos Fundamentales de POO";
            subtitleLabel.Text = "Explora la teoría detrás de las Clases, Atributos, Constructores y Objetos en C#.";
            ShowControl(dashboardControl);
        }

        public void NavigateToFisica()
        {
            SetActiveButton(btnFisica);
            titleLabel.Text = "Física: Tiro Parabólico";
            subtitleLabel.Text = "Construye objetos de la clase Proyectil y analiza su trayectoria según velocidad, ángulo y gravedad.";
            ShowControl(fisicaControl);
        }

        public void NavigateToQuimica()
        {
            SetActiveButton(btnQuimica);
            titleLabel.Text = "Química: Ley de Gases Ideales";
            subtitleLabel.Text = "Instancia la clase GasIdeal aportando tres variables de estado y calculando dinámicamente la faltante.";
            ShowControl(quimicaControl);
        }

        public void NavigateToGeometria()
        {
            SetActiveButton(btnGeometria);
            titleLabel.Text = "Geometría: Teorema del Triángulo";
            subtitleLabel.Text = "Define los atributos de un Triángulo y comprueba la validez del objeto y su área.";
            ShowControl(geometriaControl);
        }

        public void NavigateToFinanzas()
        {
            SetActiveButton(btnFinanzas);
            titleLabel.Text = "Finanzas: Crecimiento de Inversión";
            subtitleLabel.Text = "Simula interés compuesto parametrizando un objeto y graficando su proyección anual.";
            ShowControl(finanzasControl);
        }

        public void NavigateToHistorial()
        {
            SetActiveButton(btnHistorial);
            titleLabel.Text = "Historial de Objetos Instanciados";
            subtitleLabel.Text = "Inspecciona la lista de objetos guardados en memoria, observando su estado real y código de instanciación.";
            historialControl.ActualizarHistorial();
            ShowControl(historialControl);
        }
    }
}
