using System;
using System.Collections.Generic;
using System.Text; // Agregar esta directiva para usar Encoding
using Ejercicio_1.Models;

namespace Ejercicio_1
{
    class Program
    {
        const double DISTANCIA_FIJA = 100000.0;

        static void Main(string[] args)
        {
            // Mover la configuración de OutputEncoding dentro del método Main
            Console.OutputEncoding = Encoding.UTF8;

            var flota = new List<Vehiculo>();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("=== FleetManager S.A. - Menú ===");
                Console.WriteLine("1. Registrar Vehículo");
                Console.WriteLine("2. Ver Costos Operacionales");
                Console.WriteLine("3. Calcular Costo Total de Flota (Consumo Fijo)");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                var opcion = Console.ReadLine();

                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarVehiculo(flota);
                        break;
                    case "2":
                        VerCostos(flota);
                        break;
                    case "3":
                        CalcularCostoTotalFlota(flota);
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                Console.WriteLine();
            }

            Console.WriteLine("Saliendo... Pulse una tecla para cerrar.");
            Console.ReadKey();
        }

        static void RegistrarVehiculo(List<Vehiculo> flota)
        {
            Console.WriteLine("Registrar Vehículo:");
            Console.WriteLine("1. Autobús");
            Console.WriteLine("2. Camión");
            Console.Write("Seleccione el tipo de vehículo: ");
            var tipo = Console.ReadLine();

            Console.Write("Matrícula: ");
            var matricula = Console.ReadLine();

            double consumo = LeerDouble("Consumo de combustible (litros por cada 100 km): ");

            switch (tipo)
            {
                case "1":
                    double capacidad = LeerDouble("Capacidad máxima (número de plazas): ");
                    var autobus = new Autobus(matricula, consumo, capacidad);
                    flota.Add(autobus);
                    Console.WriteLine("Autobús registrado correctamente.");
                    break;

                case "2":
                    double peaje = LeerDouble("Peaje anual (€): ");
                    var camion = new Camion(matricula, consumo, peaje);
                    flota.Add(camion);
                    Console.WriteLine("Camión registrado correctamente.");
                    break;

                default:
                    Console.WriteLine("Tipo de vehículo no válido.");
                    break;
            }
        }

        static void VerCostos(List<Vehiculo> flota)
        {
            if (flota.Count == 0)
            {
                Console.WriteLine("No hay vehículos registrados.");
                return;
            }

            Console.WriteLine("Costos Operacionales por Vehículo:");
            foreach (var v in flota)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine(v.ToString());
                double costoKm = v.CalcularCostoPorKm();
                Console.WriteLine($"Coste operacional por km: {costoKm:F4} €");
            }
            Console.WriteLine("----------------------------------------");
        }

        static void CalcularCostoTotalFlota(List<Vehiculo> flota)
        {
            if (flota.Count == 0)
            {
                Console.WriteLine("No hay vehículos registrados.");
                return;
            }

            double total = 0.0;
            foreach (var v in flota)
            {
                total += v.CalcularCostoPorKm() * DISTANCIA_FIJA;
            }

            Console.WriteLine($"Costo total de la flota para {DISTANCIA_FIJA:N1} km por vehículo: {total:F2} €");
        }

        static double LeerDouble(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                var entrada = Console.ReadLine();
                if (double.TryParse(entrada, out double valor))
                {
                    if (valor < 0)
                    {
                        Console.WriteLine("Valor negativo detectado. Se asignará 0.0 como medida preventiva.");
                        return 0.0;
                    }
                    return valor;
                }
                Console.WriteLine("Entrada no válida. Introduzca un número válido.");
            }
        }
    }
}