using Controlador;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Visual
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EventoController controlador = new EventoController();
            List<EventoDTO> eventos = controlador.ObtenerEventos();

            Console.WriteLine("=== LISTA DE EVENTOS ===\n");

            for (int i = 0; i < eventos.Count; i++)
            {
                EventoDTO e = eventos[i];
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"ID: {e.EventoId}");
                Console.WriteLine($"Nombre: {e.Nombre}");
                Console.WriteLine($"Descripción: {e.Descripcion}");
                Console.WriteLine($"Capacidad Máxima: {e.CapacidadMaxima}");
                Console.WriteLine($"Capacidad Actual (Disponible): {e.CapacidadActual}");
                Console.WriteLine("---------------------------------");
            }

            Console.ReadLine();
        }
    }
}
