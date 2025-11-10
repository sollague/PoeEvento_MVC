using Modelo;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controlador
{
    public class EventoController
    {
        public List<EventoDTO> ObtenerEventos()
        {
            // Obtenemos los datos del modelo
            List<EventoModel> modelos = EventoModel.ObtenerTodos();

            // Convertimos cada modelo en un DTO
            List<EventoDTO> dtos = new List<EventoDTO>();
            for (int i = 0; i < modelos.Count; i++)
            {
                EventoModel m = modelos[i];
                EventoDTO dto = new EventoDTO
                {
                    EventoId = m.EventoId,
                    Nombre = m.Nombre,
                    Descripcion = m.Descripcion,
                    CapacidadMaxima = m.capacidadMaxima(),
                    CapacidadActual = m.obtenerDisponibilidad()
                };
                dtos.Add(dto);
            }

            return dtos;
        }
    }
}
