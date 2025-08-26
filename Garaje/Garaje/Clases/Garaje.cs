using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garaje.Clases
{
    internal class Garaje
    {

        private int numeroGaraje { get; set; }
        private string descripcion { get; set; }
        private int capacidadEspacios { get; set; }
        private int espaciosOcupados { get; set; }

        public Garaje(int numeroGaraje, string descripcion, int capacidadEspacios, int espaciosOcupados)
        {
            this.numeroGaraje = numeroGaraje;
            this.descripcion = descripcion;
            this.capacidadEspacios = capacidadEspacios;
            this.espaciosOcupados = 0;
        }

        public int espaciosDisponibles()
        {
            return capacidadEspacios - espaciosOcupados;
        }

        public void actualizarEspaciosOcupados(int solicitados)
        {
            espaciosOcupados = espaciosOcupados + solicitados;

            // Validación de capacidad
            if (espaciosOcupados > capacidadEspacios)
            {
                espaciosOcupados = capacidadEspacios;
                Console.WriteLine("Garaje lleno...");
            }


            espaciosOcupados = capacidadEspacios;
            Console.WriteLine("Garaje lleno...");
        }

        public void mostrarInformacion()
        {
            Console.WriteLine("Número de Garaje: " + numeroGaraje);
            Console.WriteLine("Descripción: " + descripcion);
            Console.WriteLine("Capacidad Total: " + capacidadEspacios);
            Console.WriteLine("Espacios Ocupados: " + espaciosOcupados);
            Console.WriteLine("Espacios Disponibles: " + espaciosDisponibles());
            Console.WriteLine("-----------------------------");
        }

    
    }
}
// 10 cap 3 ocu
// 7 disp
// 4 sol (Valiación 4 