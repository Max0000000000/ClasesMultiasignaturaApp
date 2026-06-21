using System;

namespace ClasesMultiasignaturaApp.Models
{
    public interface IObjetoInstanciable
    {
        string Asignatura { get; }
        string DetallesAtributos { get; }
        string DetallesResultados { get; }
        string CodigoConstruccion { get; }
        DateTime FechaCreacion { get; }
    }
}
