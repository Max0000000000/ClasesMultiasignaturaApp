using System;

namespace ClasesMultiasignaturaApp.Models
{
    public class Triangulo : IObjetoInstanciable
    {
        // Atributos de la clase
        public double LadoA { get; private set; }
        public double LadoB { get; private set; }
        public double LadoC { get; private set; }
        public DateTime FechaCreacion { get; } = DateTime.Now;

        // Propiedades de la interfaz
        public string Asignatura => "Geometría";
        public string DetallesAtributos => $"Lados: A={LadoA:F1}, B={LadoB:F1}, C={LadoC:F1}";
        public string DetallesResultados => $"Área: {CalcularArea():F2}, Perímetro: {CalcularPerimetro():F1}, Tipo: {ObtenerTipo()}";
        public string CodigoConstruccion => $"Triangulo triangulo = new Triangulo({LadoA:F1}, {LadoB:F1}, {LadoC:F1});";

        // Constructor
        public Triangulo(double ladoA, double ladoB, double ladoC)
        {
            if (ladoA <= 0 || ladoB <= 0 || ladoC <= 0)
            {
                throw new ArgumentOutOfRangeException("Los lados del triángulo deben ser mayores a cero.");
            }

            // Validar la desigualdad triangular
            if (!ValidarDesigualdad(ladoA, ladoB, ladoC))
            {
                throw new InvalidOperationException("Los lados proporcionados no forman un triángulo válido (la suma de dos lados siempre debe ser mayor al tercero).");
            }

            LadoA = ladoA;
            LadoB = ladoB;
            LadoC = ladoC;
        }

        private static bool ValidarDesigualdad(double a, double b, double c)
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        // Métodos que modifican estado (Void)
        /// <summary>
        /// Método con parámetros que NO regresa valor (void).
        /// Modifica el estado del objeto en tiempo de ejecución multiplicando cada lado por un factor.
        /// </summary>
        public void Escalar(double factor)
        {
            if (factor <= 0)
                throw new ArgumentOutOfRangeException(nameof(factor), "El factor de escala debe ser mayor a cero.");
            
            LadoA *= factor;
            LadoB *= factor;
            LadoC *= factor;
        }

        /// <summary>
        /// Método sin parámetros que NO regresa valor (void).
        /// Restablece los lados del triángulo al escaleno clásico de 3, 4 y 5 unidades.
        /// </summary>
        public void ResetearAEscalenodePrueba()
        {
            LadoA = 3.0;
            LadoB = 4.0;
            LadoC = 5.0;
        }

        // Métodos de cálculo y análisis
        public double CalcularPerimetro()
        {
            return LadoA + LadoB + LadoC;
        }

        public double CalcularArea()
        {
            // Fórmula de Herón: Área = sqrt(s * (s - a) * (s - b) * (s - c))
            // donde s es el semiperímetro: s = (a + b + c) / 2
            double s = CalcularPerimetro() / 2.0;
            return Math.Sqrt(s * (s - LadoA) * (s - LadoB) * (s - LadoC));
        }

        public string ObtenerTipo()
        {
            // Tolerancia para comparaciones de punto flotante
            const double epsilon = 0.0001;

            bool ab = Math.Abs(LadoA - LadoB) < epsilon;
            bool bc = Math.Abs(LadoB - LadoC) < epsilon;
            bool ac = Math.Abs(LadoA - LadoC) < epsilon;

            if (ab && bc)
            {
                return "Equilátero";
            }
            else if (ab || bc || ac)
            {
                return "Isósceles";
            }
            else
            {
                return "Escaleno";
            }
        }

        /// <summary>
        /// Obtiene los ángulos internos del triángulo en grados utilizando la ley de cosenos.
        /// </summary>
        public (double AnguloA, double AnguloB, double AnguloC) CalcularAngulos()
        {
            // Ley de cosenos: a² = b² + c² - 2bc * cos(A) => cos(A) = (b² + c² - a²) / 2bc
            double anguloA = Math.Acos((LadoB * LadoB + LadoC * LadoC - LadoA * LadoA) / (2 * LadoB * LadoC)) * 180.0 / Math.PI;
            double anguloB = Math.Acos((LadoA * LadoA + LadoC * LadoC - LadoB * LadoB) / (2 * LadoA * LadoC)) * 180.0 / Math.PI;
            double anguloC = 180.0 - (anguloA + anguloB); // Asegurar que sumen exactamente 180

            return (anguloA, anguloB, anguloC);
        }
    }
}
