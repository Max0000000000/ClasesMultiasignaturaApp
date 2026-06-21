using System;

namespace ClasesMultiasignaturaApp.Models
{
    public class GasIdeal : IObjetoInstanciable
    {
        // Atributos de la clase
        public double Presion { get; private set; }     // atm
        public double Volumen { get; private set; }     // L
        public double Moles { get; private set; }       // mol
        public double Temperatura { get; private set; } // K
        public double ConstanteR { get; }               // L*atm/(mol*K)
        public string VariableCalculada { get; }
        public DateTime FechaCreacion { get; } = DateTime.Now;

        // Propiedades de la interfaz
        public string Asignatura => "Química (Gases Ideales)";
        public string DetallesAtributos => $"P: {Presion:F3} atm, V: {Volumen:F2} L, n: {Moles:F3} mol, T: {Temperatura:F1} K";
        public string DetallesResultados => $"Variable resuelta: {VariableCalculada}. Energía Cinética Promedio: {CalcularEnergiaCineticaPromedio():F2} J/mol";
        public string CodigoConstruccion => 
            $"// Se instanció resolviendo la variable '{VariableCalculada}'\n" +
            $"GasIdeal gas = new GasIdeal({FormatNullable(Presion, "Presion")}, {FormatNullable(Volumen, "Volumen")}, {FormatNullable(Moles, "Moles")}, {FormatNullable(Temperatura, "Temperatura")});";

        private string FormatNullable(double valor, string nombreVar)
        {
            return VariableCalculada.Equals(nombreVar, StringComparison.OrdinalIgnoreCase) ? "null" : $"{valor:F3}";
        }

        // Constructor
        public GasIdeal(double? presion, double? volumen, double? moles, double? temperatura, double constanteR = 0.0821)
        {
            ConstanteR = constanteR;

            // Contar cuántos son nulos
            int nulos = 0;
            if (!presion.HasValue) nulos++;
            if (!volumen.HasValue) nulos++;
            if (!moles.HasValue) nulos++;
            if (!temperatura.HasValue) nulos++;

            if (nulos != 1)
            {
                throw new ArgumentException("Debe proporcionar exactamente 3 de las 4 variables de estado (P, V, n, T) para calcular la restante.");
            }

            // Validar que los valores proporcionados sean mayores que cero
            if (presion.HasValue && presion.Value <= 0) throw new ArgumentOutOfRangeException(nameof(presion), "La presión debe ser mayor a cero.");
            if (volumen.HasValue && volumen.Value <= 0) throw new ArgumentOutOfRangeException(nameof(volumen), "El volumen debe ser mayor a cero.");
            if (moles.HasValue && moles.Value <= 0) throw new ArgumentOutOfRangeException(nameof(moles), "El número de moles debe ser mayor a cero.");
            if (temperatura.HasValue && temperatura.Value <= 0) throw new ArgumentOutOfRangeException(nameof(temperatura), "La temperatura en Kelvin debe ser mayor a cero.");

            // Resolver la variable faltante
            if (!presion.HasValue)
            {
                Presion = (moles.Value * ConstanteR * temperatura.Value) / volumen.Value;
                Volumen = volumen.Value;
                Moles = moles.Value;
                Temperatura = temperatura.Value;
                VariableCalculada = "Presion";
            }
            else if (!volumen.HasValue)
            {
                Volumen = (moles.Value * ConstanteR * temperatura.Value) / presion.Value;
                Presion = presion.Value;
                Moles = moles.Value;
                Temperatura = temperatura.Value;
                VariableCalculada = "Volumen";
            }
            else if (!moles.HasValue)
            {
                Moles = (presion.Value * volumen.Value) / (ConstanteR * temperatura.Value);
                Presion = presion.Value;
                Volumen = volumen.Value;
                Temperatura = temperatura.Value;
                VariableCalculada = "Moles";
            }
            else // !temperatura.HasValue
            {
                Temperatura = (presion.Value * volumen.Value) / (moles.Value * ConstanteR);
                Presion = presion.Value;
                Volumen = volumen.Value;
                Moles = moles.Value;
                VariableCalculada = "Temperatura";
            }
        }

        // Métodos de cálculo químico
        public double CalcularEnergiaCineticaPromedio()
        {
            // Ec = 1.5 * R_joules * T
            // R en Joules = 8.314 J/(mol * K)
            const double R_Joules = 8.314;
            return 1.5 * R_Joules * Temperatura;
        }

        /// <summary>
        /// Devuelve la velocidad cuadrática media aproximada para un gas como el Helio (M = 0.004 kg/mol)
        /// v_rms = sqrt(3 * R * T / M)
        /// </summary>
        public double CalcularVelocidadMediaHelio()
        {
            const double M_Helio = 0.004; // kg/mol
            const double R_Joules = 8.314;
            return Math.Sqrt((3 * R_Joules * Temperatura) / M_Helio);
        }

        // Métodos que modifican estado (Void)
        /// <summary>
        /// Método con parámetros que NO regresa valor (void).
        /// Modifica el estado del objeto en tiempo de ejecución.
        /// </summary>
        public void CalentarGasIsochorico(double incrementoK)
        {
            if (Temperatura + incrementoK <= 0)
                throw new InvalidOperationException("La temperatura resultante debe ser mayor a cero Kelvin.");
            
            Temperatura += incrementoK;

            // Recalculamos Presión basándonos en volumen y moles constantes (Ley de Gay-Lussac)
            // P = nRT / V
            Presion = (Moles * ConstanteR * Temperatura) / Volumen;
        }

        /// <summary>
        /// Método sin parámetros que NO regresa valor (void).
        /// Restablece las condiciones estándar de temperatura y presión (TPN).
        /// </summary>
        public void RestablecerCondicionesNormales()
        {
            Presion = 1.0;
            Volumen = 22.414;
            Moles = 1.0;
            Temperatura = 273.15;
        }
    }
}
