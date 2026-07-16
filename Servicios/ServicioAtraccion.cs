using System;
using System.Collections.Generic;
using ParqueDiversiones.Modelos;

namespace ParqueDiversiones.Servicios
{
    public class ServicioAtraccion
    {
        private ColaAtraccion _cola;

        public ServicioAtraccion()
        {
            _cola = new ColaAtraccion();
        }

        public void RegistrarPersona(string nombre, int ticket)
        {
            if (_cola.EstaLlena)
            {
                Console.WriteLine("\n⚠️ ¡ATENCIÓN! La atracción está llena (30/30 asientos).");
                return;
            }

            if (_cola.BuscarPorTicket(ticket) != null)
            {
                Console.WriteLine("\n⚠️ El número de ticket ya existe.");
                return;
            }

            Persona nuevaPersona = new Persona(nombre, ticket);
            _cola.Encolar(nuevaPersona);
            Console.WriteLine($"\n✅ {nombre} (Ticket #{ticket}) se unió a la cola.");
        }

        public void AtenderPersona()
        {
            if (_cola.EstaVacia)
            {
                Console.WriteLine("\n⚠️ No hay personas en la cola.");
                return;
            }

            Persona atendida = _cola.Desencolar();
            Console.WriteLine($"\n🎢 {atendida.Nombre} subió a la atracción!");
        }

        public void VerSiguienteEnCola()
        {
            if (_cola.EstaVacia)
            {
                Console.WriteLine("\n⚠️ La cola está vacía.");
                return;
            }

            Persona siguiente = _cola.VerSiguiente();
            Console.WriteLine($"\n👉 Siguiente: {siguiente}");
        }

        public void MostrarReporteríaCompleta()
        {
            Console.WriteLine("\n--- 📋 REPORTERÍA ---");
            Console.WriteLine($"Asientos: {_cola.CantidadActual}/30");
            
            if (_cola.EstaVacia)
            {
                Console.WriteLine("Cola vacía.");
            }
            else
            {
                var lista = _cola.ListarCola();
                int posicion = 1;
                foreach (var persona in lista)
                {
                    Console.WriteLine($"  {posicion}. {persona}");
                    posicion++;
                }
            }
        }

        public void BuscarPersona(int ticket)
        {
            Persona encontrada = _cola.BuscarPorTicket(ticket);
            if (encontrada != null)
            {
                Console.WriteLine($"\n✅ Encontrado: {encontrada}");
            }
            else
            {
                Console.WriteLine("\n❌ No encontrado.");
            }
        }

        public int ObtenerCantidadEnEspera()
        {
            return _cola.CantidadActual;
        }
    }
}