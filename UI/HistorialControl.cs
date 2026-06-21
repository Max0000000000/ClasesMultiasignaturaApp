using System;
using System.Drawing;
using System.Windows.Forms;
using ClasesMultiasignaturaApp.Models;

namespace ClasesMultiasignaturaApp.UI
{
    public class HistorialControl : UserControl
    {
        private DataGridView dgvObjetos;
        private TextBox txtCodigoCompleto;
        private ModernButton btnLimpiar;
        private Label lblContador;

        public HistorialControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(16, 16, 22);

            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));     // Top Header / Bar
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));      // Grid Table
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));      // Code Viewer below

            // ================== BARRA SUPERIOR ==================
            Panel topBar = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5)
            };

            lblContador = new Label
            {
                Text = "Objetos instanciados en memoria: 0",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 180, 255),
                Location = new Point(10, 12),
                AutoSize = true
            };

            btnLimpiar = new ModernButton
            {
                Text = "🗑️ Limpiar Memoria",
                Size = new Size(150, 30),
                Location = new Point(550, 8),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                NormalColor = Color.FromArgb(180, 50, 50),
                HoverColor = Color.FromArgb(200, 70, 70),
                PressedColor = Color.FromArgb(140, 30, 30),
                AccentColor = Color.White
            };
            btnLimpiar.Click += BtnLimpiar_Click;

            topBar.Controls.Add(lblContador);
            topBar.Controls.Add(btnLimpiar);
            mainLayout.Controls.Add(topBar, 0, 0);

            // ================== REJILLA DE OBJETOS (GRID) ==================
            dgvObjetos = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(24, 24, 34),
                ForeColor = Color.FromArgb(240, 240, 245),
                GridColor = Color.FromArgb(40, 40, 55),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 30,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 28 }
            };

            // Estilos del header del grid
            dgvObjetos.EnableHeadersVisualStyles = false;
            dgvObjetos.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(32, 32, 45),
                ForeColor = Color.FromArgb(0, 180, 255),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            // Estilo de filas del grid
            dgvObjetos.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(24, 24, 34),
                ForeColor = Color.FromArgb(220, 220, 230),
                SelectionBackColor = Color.FromArgb(45, 45, 65),
                SelectionForeColor = Color.FromArgb(0, 255, 204),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            // Agregar columnas
            dgvObjetos.Columns.Add("Asignatura", "Asignatura / Clase");
            dgvObjetos.Columns.Add("Atributos", "Atributos del Objeto (Estado)");
            dgvObjetos.Columns.Add("Resultados", "Resultados del Comportamiento");
            dgvObjetos.Columns.Add("Fecha", "Fecha Instanciación");

            // Configurar anchos relativos
            dgvObjetos.Columns[0].FillWeight = 20;
            dgvObjetos.Columns[1].FillWeight = 35;
            dgvObjetos.Columns[2].FillWeight = 30;
            dgvObjetos.Columns[3].FillWeight = 15;

            dgvObjetos.SelectionChanged += DgvObjetos_SelectionChanged;

            // Panel contenedor para dar bordes redondeados al Grid
            ModernPanel gridContainer = new ModernPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 5, 10, 5),
                FillColor = Color.FromArgb(24, 24, 34),
                BorderColor = Color.FromArgb(45, 45, 60)
            };
            gridContainer.Controls.Add(dgvObjetos);
            mainLayout.Controls.Add(gridContainer, 0, 1);

            // ================== VISUALIZADOR DE CÓDIGO (BOTTOM) ==================
            TableLayoutPanel codeViewerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10, 5, 10, 10)
            };
            codeViewerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            codeViewerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblCodeTitle = new Label
            {
                Text = "💻 Código C# Equivalente en Memoria:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 204),
                Dock = DockStyle.Fill
            };
            codeViewerLayout.Controls.Add(lblCodeTitle, 0, 0);

            txtCodigoCompleto = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 24, 34),
                ForeColor = Color.FromArgb(0, 230, 120),
                Font = new Font("Consolas", 9.5F),
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            codeViewerLayout.Controls.Add(txtCodigoCompleto, 0, 1);

            mainLayout.Controls.Add(codeViewerLayout, 0, 2);

            this.Controls.Add(mainLayout);
        }

        public void ActualizarHistorial()
        {
            dgvObjetos.Rows.Clear();
            txtCodigoCompleto.Clear();

            var historial = MainForm.HistorialObjetos;
            lblContador.Text = $"Objetos instanciados en memoria: {historial.Count}";

            for (int i = 0; i < historial.Count; i++)
            {
                var obj = historial[i];
                dgvObjetos.Rows.Add(
                    obj.Asignatura,
                    obj.DetallesAtributos,
                    obj.DetallesResultados,
                    obj.FechaCreacion.ToString("HH:mm:ss")
                );
                // Vincular el objeto real en el tag de la fila
                dgvObjetos.Rows[i].Tag = obj;
            }

            // Seleccionar la primera fila si hay elementos
            if (dgvObjetos.Rows.Count > 0)
            {
                dgvObjetos.Rows[0].Selected = true;
            }
        }

        private void DgvObjetos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvObjetos.SelectedRows.Count > 0)
            {
                var row = dgvObjetos.SelectedRows[0];
                var obj = row.Tag as IObjetoInstanciable;
                if (obj != null)
                {
                    txtCodigoCompleto.Text = 
                        $"// OBJETO GUARDADO EN MEMORIA (HISTORIAL)\n" +
                        $"// Asignatura: {obj.Asignatura}\n" +
                        $"// Fecha de creación: {obj.FechaCreacion:yyyy-MM-dd HH:mm:ss}\n" +
                        $"// Estado de Atributos: {obj.DetallesAtributos}\n" +
                        $"// Estado de Métodos: {obj.DetallesResultados}\n\n" +
                        $"{obj.CodigoConstruccion}";
                }
            }
            else
            {
                txtCodigoCompleto.Clear();
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            if (MainForm.HistorialObjetos.Count == 0) return;

            var result = MessageBox.Show(
                "¿Está seguro de que desea limpiar la memoria? Esto eliminará todos los objetos instanciados del registro.",
                "Limpiar Memoria de Objetos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                MainForm.HistorialObjetos.Clear();
                ActualizarHistorial();
            }
        }
    }
}
