using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class EventoModel
    {
        public int EventoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Capacidad { get; set; }

        // Supongamos que 10 entradas ya están reservadas
        private int reservadas = 10;

        // Capacidad máxima
        public int capacidadMaxima()
        {
            return Capacidad;
        }

        // Disponibilidad actual
        public int obtenerDisponibilidad()
        {
            return Capacidad - reservadas;
        }

        // Simulación de base de datos temporal
        private static List<EventoModel> repositorioTemporal = new List<EventoModel>
        {
            new EventoModel { EventoId = 1, Nombre = "Concierto", Descripcion = "Show musical", Capacidad = 100 },
            new EventoModel { EventoId = 2, Nombre = "Obra de teatro", Descripcion = "Drama clásico", Capacidad = 80 },
            new EventoModel { EventoId = 3, Nombre = "Feria cultural", Descripcion = "Evento familiar", Capacidad = 150 }
        };

        public static List<EventoModel> ObtenerTodos()
        {
            return repositorioTemporal;
        }
    }

}

