using System;

namespace Ejercicio_1.Models
{
    public abstract class TransporteCarga : Vehiculo
    {
        private double peajeAnual;

        public double PeajeAnual
        {
            get => peajeAnual;
            protected set => peajeAnual = value < 0.0 ? 0.0 : value;
        }

        protected TransporteCarga(string matricula, double consumo, double peajeAnual)
            : base(matricula, consumo)
        {
            PeajeAnual = peajeAnual;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nPeaje anual: {PeajeAnual:F2} €";
        }
    }
}