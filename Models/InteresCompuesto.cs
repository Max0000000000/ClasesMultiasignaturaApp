using System;
using System.Collections.Generic;

namespace ClasesMultiasignaturaApp.Models
{
    public class InteresCompuesto : IObjetoInstanciable
    {
        // Atributos de la clase
        public double CapitalInicial { get; private set; }
        public double TasaInteresAnual { get; private set; } // En porcentaje, ej. 5.5 para 5.5%
        public int PeriodosPorAnio { get; private set; }      // 1=Anual, 2=Semestral, 4=Trimestral, 12=Mensual, 365=Diario
        public int Anios { get; private set; }
        public DateTime FechaCreacion { get; } = DateTime.Now;

        // Propiedades de la interfaz
        public string Asignatura => "Finanzas / Economía";
        public string DetallesAtributos => $"Capital: ${CapitalInicial:N2}, Tasa: {TasaInteresAnual}%, Frecuencia: {ObtenerEtiquetaPeriodo()}, Años: {Anios}";
        public string DetallesResultados => $"Final: ${CalcularMontoFinal():N2}, Ganancia: ${CalcularInteresGanado():N2}";
        public string CodigoConstruccion => $"InteresCompuesto inversion = new InteresCompuesto({CapitalInicial:F2}, {TasaInteresAnual:F2}, {PeriodosPorAnio}, {Anios});";

        // Constructor
        public InteresCompuesto(double capitalInicial, double tasaInteresAnual, int periodosPorAnio, int anios)
        {
            if (capitalInicial < 0)
                throw new ArgumentOutOfRangeException(nameof(capitalInicial), "El capital inicial no puede ser negativo.");
            
            if (tasaInteresAnual < 0)
                throw new ArgumentOutOfRangeException(nameof(tasaInteresAnual), "La tasa de interés no puede ser negativa.");
            
            if (periodosPorAnio <= 0)
                throw new ArgumentOutOfRangeException(nameof(periodosPorAnio), "La frecuencia de capitalización debe ser al menos 1 periodo al año.");
            
            if (anios <= 0)
                throw new ArgumentOutOfRangeException(nameof(anios), "El plazo en años debe ser mayor a cero.");

            CapitalInicial = capitalInicial;
            TasaInteresAnual = tasaInteresAnual;
            PeriodosPorAnio = periodosPorAnio;
            Anios = anios;
        }

        // Métodos que modifican estado (Void)
        /// <summary>
        /// Método con parámetros que NO regresa valor (void).
        /// Modifica el estado del objeto en tiempo de ejecución.
        /// </summary>
        public void ModificarTasa(double nuevaTasa)
        {
            if (nuevaTasa < 0)
                throw new ArgumentOutOfRangeException(nameof(nuevaTasa), "La tasa de interés no puede ser negativa.");
            TasaInteresAnual = nuevaTasa;
        }

        /// <summary>
        /// Método sin parámetros que NO regresa valor (void).
        /// Restablece el capital a $1,000, la tasa al 5% y el plazo a 5 años.
        /// </summary>
        public void ResetearInversion()
        {
            CapitalInicial = 1000.0;
            TasaInteresAnual = 5.0;
            PeriodosPorAnio = 1;
            Anios = 5;
        }

        // Métodos de cálculo
        public double CalcularMontoFinal()
        {
            // Fórmula: A = P * (1 + r/n)^(n*t)
            double r = TasaInteresAnual / 100.0;
            double baseCalculo = 1.0 + (r / PeriodosPorAnio);
            double exponente = PeriodosPorAnio * Anios;
            return CapitalInicial * Math.Pow(baseCalculo, exponente);
        }

        public double CalcularInteresGanado()
        {
            return CalcularMontoFinal() - CapitalInicial;
        }

        /// <summary>
        /// Obtiene el saldo detallado año por año para generar un gráfico de crecimiento.
        /// </summary>
        public List<(int Anio, double Saldo, double InteresAcumulado)> ObtenerCrecimientoAnual()
        {
            var historial = new List<(int Anio, double Saldo, double InteresAcumulado)>();
            double r = TasaInteresAnual / 100.0;

            for (int t = 0; t <= Anios; t++)
            {
                double saldo = CapitalInicial * Math.Pow(1.0 + (r / PeriodosPorAnio), PeriodosPorAnio * t);
                double interes = saldo - CapitalInicial;
                historial.Add((t, saldo, interes));
            }

            return historial;
        }

        private string ObtenerEtiquetaPeriodo()
        {
            return PeriodosPorAnio switch
            {
                1 => "Anual",
                2 => "Semestral",
                4 => "Trimestral",
                12 => "Mensual",
                365 => "Diario",
                _ => $"{PeriodosPorAnio}/año"
            };
        }
    }
}
