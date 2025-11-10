using System;

namespace Ejercicio_1.Models
{
    public abstract class TransportePasajeros : Vehiculo
    {
        private double capacidadMaxima;

        public double CapacidadMaxima
        {
            get => capacidadMaxima;
            protected set => capacidadMaxima = value < 0.0 ? 0.0 : value;
        }

        protected TransportePasajeros(string matricula, double consumo, double capacidadMaxima)
            : base(matricula, consumo)
        {
            CapacidadMaxima = capacidadMaxima;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nCapacidad máxima: {CapacidadMaxima:F0}";
        }
    }
}