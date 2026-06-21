using System;
using System.Collections.Generic;

namespace ClasesMultiasignaturaApp.Models
{
    public class Proyectil : IObjetoInstanciable
    {
        // Atributos de la clase
        public double VelocidadInicial { get; private set; }
        public double AnguloLanzamiento { get; private set; }
        public double Gravedad { get; private set; }
        public DateTime FechaCreacion { get; } = DateTime.Now;

        // Propiedades de la interfaz
        public string Asignatura => "Física (Cinemática)";
        public string DetallesAtributos => $"Velocidad: {VelocidadInicial} m/s, Ángulo: {AnguloLanzamiento}°, Gravedad: {Gravedad} m/s²";
        public string DetallesResultados => $"Alcance: {CalcularAlcanceMaximo():F2} m, Altura Máx: {CalcularAlturaMaxima():F2} m, Tiempo: {CalcularTiempoVuelo():F2} s";
        public string CodigoConstruccion => $"Proyectil proyectil = new Proyectil({VelocidadInicial:F1}, {AnguloLanzamiento:F1}, {Gravedad:F2});";

        // Constructores (demostrando sobrecarga)
        public Proyectil(double velocidadInicial, double anguloLanzamiento) 
            : this(velocidadInicial, anguloLanzamiento, 9.81)
        {
        }

        public Proyectil(double velocidadInicial, double anguloLanzamiento, double gravedad)
        {
            if (velocidadInicial < 0)
                throw new ArgumentOutOfRangeException(nameof(velocidadInicial), "La velocidad inicial no puede ser negativa.");
            
            if (anguloLanzamiento < 0 || anguloLanzamiento > 90)
                throw new ArgumentOutOfRangeException(nameof(anguloLanzamiento), "El ángulo de lanzamiento debe estar entre 0 y 90 grados.");
            
            if (gravedad <= 0)
                throw new ArgumentOutOfRangeException(nameof(gravedad), "La gravedad debe ser mayor a cero.");

            VelocidadInicial = velocidadInicial;
            AnguloLanzamiento = anguloLanzamiento;
            Gravedad = gravedad;
        }

        // Métodos que modifican estado (Void)
        /// <summary>
        /// Método con parámetros que NO regresa valor (void).
        /// Modifica el estado del objeto en tiempo de ejecución.
        /// </summary>
        public void CambiarGravedad(double nuevaGravedad)
        {
            if (nuevaGravedad <= 0)
                throw new ArgumentOutOfRangeException(nameof(nuevaGravedad), "La gravedad debe ser mayor a cero.");
            Gravedad = nuevaGravedad;
        }

        /// <summary>
        /// Método sin parámetros que NO regresa valor (void).
        /// Restablece la gravedad a su valor estándar en la Tierra.
        /// </summary>
        public void ResetearGravedad()
        {
            Gravedad = 9.81;
        }

        // Métodos de cálculo
        public double CalcularTiempoVuelo()
        {
            double anguloRadianes = AnguloLanzamiento * Math.PI / 180.0;
            return (2 * VelocidadInicial * Math.Sin(anguloRadianes)) / Gravedad;
        }

        public double CalcularAlturaMaxima()
        {
            double anguloRadianes = AnguloLanzamiento * Math.PI / 180.0;
            double velocidadVertical = VelocidadInicial * Math.Sin(anguloRadianes);
            return (velocidadVertical * velocidadVertical) / (2 * Gravedad);
        }

        public double CalcularAlcanceMaximo()
        {
            double anguloRadianes = AnguloLanzamiento * Math.PI / 180.0;
            return (VelocidadInicial * VelocidadInicial * Math.Sin(2 * anguloRadianes)) / Gravedad;
        }

        /// <summary>
        /// Calcula la posición (x, y) en un tiempo t específico.
        /// </summary>
        public (double X, double Y) ObtenerPosicionEnTiempo(double t)
        {
            if (t < 0) return (0, 0);
            double tVuelo = CalcularTiempoVuelo();
            if (t > tVuelo) t = tVuelo; // No pasa del suelo

            double anguloRadianes = AnguloLanzamiento * Math.PI / 180.0;
            double x = VelocidadInicial * Math.Cos(anguloRadianes) * t;
            double y = (VelocidadInicial * Math.Sin(anguloRadianes) * t) - (0.5 * Gravedad * t * t);
            
            return (x, Math.Max(0, y)); // Evitar valores negativos por precisión
        }

        /// <summary>
        /// Genera una lista de puntos para graficar la trayectoria.
        /// </summary>
        public List<(double X, double Y)> CalcularTrayectoria(int resolucion = 100)
        {
            var puntos = new List<(double X, double Y)>();
            double tVuelo = CalcularTiempoVuelo();
            if (tVuelo <= 0)
            {
                puntos.Add((0, 0));
                return puntos;
            }

            for (int i = 0; i <= resolucion; i++)
            {
                double t = (tVuelo / resolucion) * i;
                puntos.Add(ObtenerPosicionEnTiempo(t));
            }
            return puntos;
        }
    }
}
