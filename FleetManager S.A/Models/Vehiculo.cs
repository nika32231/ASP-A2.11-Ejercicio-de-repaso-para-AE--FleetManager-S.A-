using System;

namespace Ejercicio_1.Models
{
    public abstract class Vehiculo
    {
        // Costo operacional base fijo (€/litro)
        public const double COSTO_OPERACIONAL_BASE = 0.15;

        public string Matricula { get; }
        private double consumo; // litros por cada 100 km

        public double Consumo
        {
            get => consumo;
            protected set => consumo = value < 0.0 ? 0.0 : value;
        }

        protected Vehiculo(string matricula, double consumo)
        {
            Matricula = string.IsNullOrWhiteSpace(matricula) ? "SIN_MATRICULA" : matricula.Trim();
            Consumo = consumo; // validación en la propiedad
        }

        // Método polimórfico: calcula coste por km (euros por km)
        // Consumo está en litros por 100 km, por lo que dividimos entre 100
        public virtual double CalcularCostoPorKm()
        {
            return (Consumo / 100.0) * COSTO_OPERACIONAL_BASE;
        }

        public override string ToString()
        {
            return $"Tipo: {this.GetType().Name}\nMatrícula: {Matricula}\nConsumo (l/100km): {Consumo:F2}";
        }
    }
}