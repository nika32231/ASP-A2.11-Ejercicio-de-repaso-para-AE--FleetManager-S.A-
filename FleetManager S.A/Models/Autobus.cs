using System;

namespace Ejercicio_1.Models
{
    public class Autobus : TransportePasajeros
    {
        // Factor de desgaste fijo (1.2)
        private const double FACTOR_DESGASTE = 1.2;

        public Autobus(string matricula, double consumo, double capacidadMaxima)
            : base(matricula, consumo, capacidadMaxima)
        {
        }

        // Apoyarse en el método polimórfico de la clase base
        public override double CalcularCostoPorKm()
        {
            // Base fuel cost por km multiplicado por factor de desgaste
            return base.CalcularCostoPorKm() * FACTOR_DESGASTE;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nFactor de desgaste: {FACTOR_DESGASTE:F2}";
        }
    }
}