using System;

namespace Ejercicio_1.Models
{
    public class Camion : TransporteCarga
    {
        public Camion(string matricula, double consumo, double peajeAnual)
            : base(matricula, consumo, peajeAnual)
        {
        }

        // El camión se apoya parcialmente en la implementación base (coste de combustible)
        // y suma un coste fijo de peaje por km = PeajeAnual / 100000.0
        public override double CalcularCostoPorKm()
        {
            double costeCombustiblePorKm = base.CalcularCostoPorKm();
            double costePeajePorKm = PeajeAnual / 100000.0;
            return costeCombustiblePorKm + costePeajePorKm;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nCoste fijo de peaje por km (estimado): {(PeajeAnual / 100000.0):F6} €";
        }
    }
}