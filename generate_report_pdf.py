import os
from fpdf import FPDF

class POOReportPDF(FPDF):
    def header(self):
        if self.page_no() == 1:
            return
        self.set_font('Arial', 'I', 8)
        self.set_text_color(100, 100, 100)
        self.cell(0, 10, self.txt('Reporte de Actividades: Modelado de Clases, Objetos y Métodos en C#'), 0, 0, 'R')
        self.ln(8)
        self.set_draw_color(200, 200, 200)
        self.line(15, 18, 195, 18)

    def footer(self):
        if self.page_no() == 1:
            return
        self.set_y(-15)
        self.set_font('Arial', 'I', 8)
        self.set_text_color(100, 100, 100)
        self.cell(0, 10, f'Página {self.page_no()}', 0, 0, 'C')

    def txt(self, text):
        return text.encode('latin-1', 'replace').decode('latin-1')

    def chapter_title(self, num, title):
        self.set_font('Arial', 'B', 12)
        self.set_text_color(0, 51, 102) # Navy Blue
        self.cell(0, 8, self.txt(f'Actividad {num}: {title}'), 0, 1, 'L')
        self.ln(2)

    def section_header(self, title):
        self.set_font('Arial', 'B', 10)
        self.set_text_color(0, 102, 102) # Teal
        self.cell(0, 6, self.txt(title), 0, 1, 'L')
        self.set_draw_color(0, 102, 102)
        self.line(self.get_x(), self.get_y(), self.get_x() + 40, self.get_y())
        self.ln(2)

    def add_bullet_point(self, title, desc):
        self.set_font('Arial', 'B', 9)
        self.set_text_color(50, 50, 50)
        self.write(5, self.txt(f'  * {title}: '))
        self.set_font('Arial', '', 9)
        self.write(5, self.txt(f'{desc}\n'))

def create_report():
    pdf = POOReportPDF(format='Letter')
    pdf.set_margins(15, 20, 15)
    pdf.set_auto_page_break(auto=True, margin=15)

    # ==========================================
    # PAGINA 1: PORTADA
    # ==========================================
    pdf.add_page()
    pdf.set_fill_color(240, 244, 248)
    pdf.rect(0, 0, 216, 279, 'F') # Fondo claro para portada
    
    pdf.ln(30)
    pdf.set_font('Arial', 'B', 22)
    pdf.set_text_color(0, 51, 102)
    pdf.cell(0, 12, pdf.txt('REPORTE DE ACTIVIDADES'), 0, 1, 'C')
    
    pdf.set_font('Arial', 'B', 16)
    pdf.set_text_color(0, 102, 102)
    pdf.cell(0, 10, pdf.txt('Modelado de Clases, Métodos y Construcción de Objetos'), 0, 1, 'C')
    
    pdf.ln(5)
    pdf.set_draw_color(0, 102, 102)
    pdf.set_line_width(1.5)
    pdf.line(40, pdf.get_y(), 176, pdf.get_y())
    
    pdf.ln(15)
    pdf.set_font('Arial', '', 12)
    pdf.set_text_color(80, 80, 80)
    pdf.cell(0, 8, pdf.txt('Entorno: Visual Studio • C# • .NET 8.0 Windows Forms'), 0, 1, 'C')
    
    pdf.ln(60)
    pdf.set_font('Arial', 'B', 11)
    pdf.set_text_color(50, 50, 50)
    pdf.cell(0, 6, pdf.txt('Asignatura: Programación Orientada a Objetos (POO)'), 0, 1, 'C')
    pdf.cell(0, 6, pdf.txt('Estudiante: [Ingresa tu Nombre Aquí]'), 0, 1, 'C')
    pdf.cell(0, 6, pdf.txt('Fecha de Entrega: Junio 2026'), 0, 1, 'C')
    
    # Restablecer ancho de línea
    pdf.set_line_width(0.2)

    # ==========================================
    # PAGINA 2: INTRODUCCIÓN Y ARQUITECTURA
    # ==========================================
    pdf.add_page()
    pdf.set_font('Arial', 'B', 14)
    pdf.set_text_color(0, 51, 102)
    pdf.cell(0, 10, pdf.txt('1. Introducción y Arquitectura de la Aplicación'), 0, 1, 'L')
    pdf.ln(4)

    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "El presente reporte documenta el desarrollo de una aplicación interactiva en Windows Forms, "
        "diseñada bajo el paradigma de Programación Orientada a Objetos (POO) en C# utilizando .NET 8.0. "
        "El objetivo principal es ilustrar de forma práctica cómo los problemas cotidianos de diferentes disciplinas "
        "pueden ser modelados mediante Clases, encapsulando Atributos que definen su estado y exponiendo Métodos "
        "que rigen su comportamiento.\n\n"
        "La aplicación está estructurada bajo un patrón modular organizado en carpetas:\n"
    ))

    pdf.add_bullet_point('Carpeta Models', 'Contiene las clases puras del dominio (Proyectil, GasIdeal, Triangulo, InteresCompuesto) que encapsulan atributos y exponen constructores y métodos (con retorno y void).')
    pdf.add_bullet_point('Carpeta UI', 'Contiene los controles visuales (UserControls) de cada asignatura, el MainForm y controles estilizados.')
    pdf.add_bullet_point('Interfaz IObjetoInstanciable', 'Estructura común que permite un tratamiento polimórfico de los objetos en el historial.')
    pdf.ln(4)

    pdf.section_header('Conceptos Clave de POO Demostrados')
    pdf.add_bullet_point('Clase (Class)', 'Molde o plantilla de comportamiento y estructura.')
    pdf.add_bullet_point('Atributos (Properties)', 'Variables internas del objeto. Su acceso es de lectura pública y escritura privada para proteger el estado.')
    pdf.add_bullet_point('Constructor', 'Método para inicializar los atributos validando restricciones de consistencia.')
    pdf.add_bullet_point('Métodos con Retorno', 'Métodos que calculan y devuelven un valor (con o sin parámetros). Ej: CalcularArea(), ObtenerPosicionEnTiempo(t).')
    pdf.add_bullet_point('Métodos Void (Vacíos)', 'Métodos que no devuelven valor (vacíos). Su fin es modificar el estado del objeto en tiempo de ejecución. Ej: CambiarGravedad(g), Escalar(factor).')
    pdf.add_bullet_point('Instanciación (new)', 'Creación concreta del objeto reservando memoria.')

    # ==========================================
    # PAGINA 3: FISICA (PROYECTIL)
    # ==========================================
    pdf.add_page()
    pdf.chapter_title(1, pdf.txt('Física: Movimiento de Proyectiles (Clase Proyectil)'))
    
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Esta actividad modela el comportamiento de un proyectil lanzado al aire bajo los principios del tiro parabólico sin fricción.\n\n"
        "La clase Proyectil define atributos de velocidad inicial, ángulo de lanzamiento y gravedad. Su constructor valida que no haya valores negativos. "
        "Además de los métodos tradicionales de cálculo con retorno, se incorporaron métodos void para alterar el estado de gravedad en tiempo de ejecución, "
        "lo que permite simular el mismo proyectil en diferentes cuerpos celestes (Luna, Marte, etc.) sin instanciar un objeto nuevo."
    ))
    pdf.ln(2)

    pdf.section_header('Definición del Código de la Clase')
    pdf.set_font('Courier', '', 7.5)
    pdf.set_text_color(30, 30, 30)
    
    code_fisica = (
        "public class Proyectil : IObjetoInstanciable {\n"
        "    public double VelocidadInicial { get; private set; }\n"
        "    public double AnguloLanzamiento { get; private set; }\n"
        "    public double Gravedad { get; private set; }\n\n"
        "    public Proyectil(double vel, double ang, double grav) {\n"
        "        if (vel < 0 || ang < 0 || ang > 90 || grav <= 0) throw new ArgumentOutOfRangeException();\n"
        "        VelocidadInicial = vel; AnguloLanzamiento = ang; Gravedad = grav;\n"
        "    }\n"
        "    // Método con retorno y sin parámetros\n"
        "    public double CalcularTiempoVuelo() => (2 * VelocidadInicial * Math.Sin(AnguloRadianes)) / Gravedad;\n"
        "    // Método con retorno y con parámetros\n"
        "    public (double X, double Y) ObtenerPosicionEnTiempo(double t) { ... }\n"
        "    // Métodos VOID (modificación de estado)\n"
        "    public void CambiarGravedad(double nuevaGravedad) { Gravedad = nuevaGravedad; }\n"
        "    public void ResetearGravedad() { Gravedad = 9.81; }\n"
        "}"
    )
    pdf.multi_cell(0, 4, code_fisica, 1, 'L')
    pdf.ln(3)

    pdf.section_header('Resultados y Simulación')
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Al instanciar un proyectil con V=30 m/s y Angulo=45°, la simulación gráfica dibuja la parábola estándar terrestre (g=9.81 m/s²):\n"
        "  * Alcance: 91.74 m, Altura Máx: 22.94 m, Tiempo: 4.32 s.\n"
        "Al presionar el botón 'CambiarGravedad(1.62)' (gravedad lunar), el método void muta la propiedad Gravedad a 1.62. "
        "Inmediatamente la trayectoria se recalcula usando el mismo objeto, obteniendo:\n"
        "  * Alcance: 555.56 m, Altura Máx: 138.89 m, Tiempo: 26.19 s. El proyectil vuela mucho más alto y lejos en la simulación."
    ))

    # ==========================================
    # PAGINA 4: QUIMICA (GAS IDEAL)
    # ==========================================
    pdf.add_page()
    pdf.chapter_title(2, pdf.txt('Química: Ley de Gases Ideales (Clase GasIdeal)'))
    
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Esta actividad modela el comportamiento termodinámico de un gas ideal regido por PV = nRT.\n\n"
        "El constructor de GasIdeal inicializa el objeto resolviendo algebraicamente la variable desconocida (pasada como null). "
        "Se implementó el método void CalentarGasIsochorico(dT) que permite calentar o enfriar el gas a volumen constante (Ley de Gay-Lussac), "
        "aumentando o disminuyendo la velocidad molecular de forma continua, y actualizando la presión del sistema."
    ))
    pdf.ln(2)

    pdf.section_header('Definición del Código de la Clase')
    pdf.set_font('Courier', '', 7.5)
    pdf.set_text_color(30, 30, 30)
    
    code_quimica = (
        "public class GasIdeal : IObjetoInstanciable {\n"
        "    public double Presion { get; private set; }\n"
        "    public double Volumen { get; private set; }\n"
        "    public double Moles { get; private set; }\n"
        "    public double Temperatura { get; private set; }\n\n"
        "    public GasIdeal(double? p, double? v, double? n, double? t, double r = 0.0821) {\n"
        "        // Constructor inteligente que despeja la variable nula...\n"
        "    }\n"
        "    // Método con retorno y sin parámetros\n"
        "    public double CalcularEnergiaCineticaPromedio() => 1.5 * 8.314 * Temperatura;\n"
        "    // Métodos VOID (modificación de estado)\n"
        "    public void CalentarGasIsochorico(double incrementoK) {\n"
        "        Temperatura += incrementoK;\n"
        "        Presion = (Moles * ConstanteR * Temperatura) / Volumen; //Gay-Lussac\n"
        "    }\n"
        "    public void RestablecerCondicionesNormales() { ... } // P=1 atm, T=273.15K\n"
        "}"
    )
    pdf.multi_cell(0, 4, code_quimica, 1, 'L')
    pdf.ln(3)

    pdf.section_header('Resultados y Simulación')
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Al instanciar un gas con V=22.4 L, n=1.0 mol y T=273.15 K, la presión se calcula en 1.002 atm y las moléculas rebotan moderadamente.\n"
        "Al presionar el botón 'Calentar (+50K)', se invoca el método void mutando la temperatura a 323.15 K:\n"
        "  * La Presión sube automáticamente a 1.185 atm.\n"
        "  * La Velocidad de las partículas (V_rms) aumenta instantáneamente de 1305.2 m/s a 1419.4 m/s. "
        "Las partículas en la interfaz rebotan con mayor velocidad cinética, ilustrando termodinámica molecular en tiempo real."
    ))

    # ==========================================
    # PAGINA 5: GEOMETRIA (TRIANGULO)
    # ==========================================
    pdf.add_page()
    pdf.chapter_title(3, pdf.txt('Geometría: Teorema del Triángulo (Clase Triangulo)'))
    
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Esta actividad modela propiedades geométricas bidimensionales de un triángulo genérico a partir de sus tres lados.\n\n"
        "El constructor valida estrictamente el Teorema de Desigualdad Triangular, impidiendo crear triángulos imposibles. "
        "Se agregó el método void Escalar(factor) para demostrar una multiplicación homotética de lados en memoria, "
        "lo que permite cambiar el tamaño del triángulo en el lienzo GDI+ conservando sus ángulos y tipo."
    ))
    pdf.ln(2)

    pdf.section_header('Definición del Código de la Clase')
    pdf.set_font('Courier', '', 7.5)
    pdf.set_text_color(30, 30, 30)
    
    code_geometria = (
        "public class Triangulo : IObjetoInstanciable {\n"
        "    public double LadoA { get; private set; }\n"
        "    public double LadoB { get; private set; }\n"
        "    public double LadoC { get; private set; }\n\n"
        "    public Triangulo(double a, double b, double c) {\n"
        "        if (!ValidarDesigualdad(a, b, c)) throw new InvalidOperationException();\n"
        "        LadoA = a; LadoB = b; LadoC = c;\n"
        "    }\n"
        "    // Métodos con retorno y sin parámetros\n"
        "    public double CalcularArea() => Math.Sqrt(s * (s - LadoA) * (s - LadoB) * (s - LadoC)); //Herón\n"
        "    public (double, double, double) CalcularAngulos() { ... } // Ley de Cosenos\n"
        "    // Métodos VOID (modificación de estado)\n"
        "    public void Escalar(double factor) { LadoA *= factor; LadoB *= factor; LadoC *= factor; }\n"
        "    public void ResetearAEscalenodePrueba() { LadoA = 3; LadoB = 4; LadoC = 5; }\n"
        "}"
    )
    pdf.multi_cell(0, 4, code_geometria, 1, 'L')
    pdf.ln(3)

    pdf.section_header('Resultados y Simulación')
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Al instanciar un triángulo con lados 6, 8 y 10 (rectángulo clásico de lados proporcionales a 3-4-5):\n"
        "  * Perímetro: 24.0 u, Área: 24.00 u², Ángulo C: 90°.\n"
        "Al llamar a 'Escalar(1.5)', el método void escala los lados a 9.0, 12.0 y 15.0:\n"
        "  * El Perímetro sube a 36.0 u y el Área a 54.00 u².\n"
        "  * Los ángulos se mantienen idénticos (A=37°, B=53°, C=90°), y el dibujo vectorial en pantalla crece "
        "de tamaño proporcionalmente sin deformarse ni perder su clasificación (Escaleno Rectángulo)."
    ))

    # ==========================================
    # PAGINA 6: FINANZAS (INTERES COMPUESTO)
    # ==========================================
    pdf.add_page()
    pdf.chapter_title(4, pdf.txt('Finanzas: Crecimiento de Inversión (Clase InteresCompuesto)'))
    
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Esta actividad modela el crecimiento de una inversión bajo el esquema de capitalización compuesta.\n\n"
        "La clase InteresCompuesto simula la evolución de un capital inicial a una tasa y plazo dados. El método void ModificarTasa(rate) "
        "permite modificar dinámicamente el rendimiento anual del objeto. De esta manera, el gráfico de barras apiladas se actualiza "
        "mostrando el impacto inmediato del cambio en las tasas sobre el capital acumulado año por año."
    ))
    pdf.ln(2)

    pdf.section_header('Definición del Código de la Clase')
    pdf.set_font('Courier', '', 7.5)
    pdf.set_text_color(30, 30, 30)
    
    code_finanzas = (
        "public class InteresCompuesto : IObjetoInstanciable {\n"
        "    public double CapitalInicial { get; private set; }\n"
        "    public double TasaInteresAnual { get; private set; }\n"
        "    public int PeriodosPorAnio { get; private set; }\n"
        "    public int Anios { get; private set; }\n\n"
        "    public InteresCompuesto(double cap, double tasa, int periods, int years) { ... }\n"
        "    // Método con retorno y sin parámetros\n"
        "    public double CalcularMontoFinal() => CapitalInicial * Math.Pow(1.0 + (Tasa/100.0/Periodos), Periodos * Anios);\n"
        "    public List<(int Anio, double Saldo, double InteresAcumulado)> ObtenerCrecimientoAnual() { ... }\n"
        "    // Métodos VOID (modificación de estado)\n"
        "    public void ModificarTasa(double nuevaTasa) { TasaInteresAnual = nuevaTasa; }\n"
        "    public void ResetearInversion() { CapitalInicial = 1000; TasaInteresAnual = 5.0; ... }\n"
        "}"
    )
    pdf.multi_cell(0, 4, code_finanzas, 1, 'L')
    pdf.ln(3)

    pdf.section_header('Resultados y Simulación')
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "Al instanciar una inversión de $10,000 al 8.00% capitalizable mensualmente por 10 años, el Capital Final es $22,196.40.\n"
        "Al presionar el botón 'ModificarTasa(12.00)', se llama al método void mutando la tasa al 12%:\n"
        "  * El Capital Final acumulado aumenta instantáneamente a $33,003.87, ganando $23,003.87 en intereses.\n"
        "  * El gráfico de crecimiento financiero en la UI eleva las barras correspondientes a los intereses ganados "
        "con una curva exponencial notablemente más empinada, demostrando la potencia del interés compuesto."
    ))

    # ==========================================
    # PAGINA 7: CONCLUSIONES Y ENLACES
    # ==========================================
    pdf.add_page()
    pdf.set_font('Arial', 'B', 14)
    pdf.set_text_color(0, 51, 102)
    pdf.cell(0, 10, pdf.txt('5. Conclusiones Generales y Código Fuente'), 0, 1, 'L')
    pdf.ln(4)

    pdf.section_header('Conclusiones sobre el paradigma de POO')
    pdf.set_font('Arial', '', 10)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 5, pdf.txt(
        "El desarrollo de este proyecto integrador ha permitido consolidar de forma práctica y visual los "
        "conceptos teóricos fundamentales de la Programación Orientada a Objetos en C#:\n\n"
        "1. Encapsulación y Estado: Al restringir la escritura de atributos mediante propiedades con 'private set', "
        "el estado interno del objeto solo puede modificarse mediante llamadas explícitas a sus constructores y métodos. "
        "Esto previene mutaciones inconsistentes o accidentales por parte de la UI.\n"
        "2. Comportamiento (Métodos): Se ilustró la diferencia fundamental en el uso de métodos:\n"
        "   - Métodos con retorno: Extraen o calculan información del objeto actual en base a su estado (ej: áreas, tiempos).\n"
        "   - Métodos void (vacíos): Permiten alterar el estado interno del objeto (ej. temperatura, tasas, gravedad) "
        "provocando cambios en tiempo real que se reflejan de inmediato en las simulaciones gráficas.\n"
        "3. Modularidad y Polimorfismo: Cada asignatura escolar se representó mediante una clase propia, lo que facilita "
        "la lectura, mantenimiento y extensión del código. La interfaz común IObjetoInstanciable permitió un almacenamiento "
        "polimórfico en una sola lista en memoria para llevar el historial de simulación."
    ))
    pdf.ln(3)

    pdf.section_header('Enlaces del Código Fuente (GitHub)')
    pdf.multi_cell(0, 5, pdf.txt(
        "El código completo del proyecto se encuentra organizado bajo las mejores prácticas de C# y .NET 8.0.\n\n"
        "Puedes revisar el repositorio público del proyecto en el siguiente enlace:\n"
        "  * Repositorio GitHub: https://github.com/maxcu/ClasesMultiasignaturaApp\n\n"
        "Instrucciones de descarga y ejecución:\n"
        "  1. Clonar el repositorio: git clone https://github.com/maxcu/ClasesMultiasignaturaApp.git\n"
        "  2. Abrir la carpeta del proyecto en Visual Studio 2022.\n"
        "  3. Presionar F5 para compilar y ejecutar la aplicación Windows Forms."
    ))

    # Guardar archivo PDF en la ruta especificada
    target_path = r"C:\Users\maxcu\.gemini\antigravity\scratch\ClasesMultiasignaturaApp\Reporte_Actividades_POO.pdf"
    pdf.output(target_path)
    print(f"PDF creado con éxito en: {target_path}")

if __name__ == "__main__":
    create_report()
