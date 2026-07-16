using System.Collections.Generic;
using System.Linq;

namespace ParqueDiversiones.Modelos
{
    public class ColaAtraccion
    {
        // Encapsulamos la cola nativa de C#
        private Queue<Persona> _cola;
        
        // Atributo para el límite exacto de asientos
        public int CapacidadMaxima { get; } = 30;

        // Propiedades de solo lectura para el estado de la cola
        public int CantidadActual => _cola.Count;
        public bool EstaLlena => _cola.Count >= CapacidadMaxima;
        public bool EstaVacia => _cola.Count == 0;

        public ColaAtraccion()
        {
            _cola = new Queue<Persona>();
        }

        // Operación FIFO: Encolar (Agregar al final)
        public void Encolar(Persona persona)
        {
            _cola.Enqueue(persona);
        }

        // Operación FIFO: Desencolar (Sacar del frente)
        public Persona Desencolar()
        {
            return _cola.Dequeue();
        }

        // Operación: Ver el siguiente sin sacar (Peek)
        public Persona VerSiguiente()
        {
            return _cola.Peek();
        }

        // Reportería: Listar todos los elementos
        public List<Persona> ListarCola()
        {
            return _cola.ToList();
        }

        // Funcionalidad extra: Buscar por número de ticket
        public Persona BuscarPorTicket(int ticket)
        {
            return _cola.FirstOrDefault(p => p.NumeroTicket == ticket);
        }
    }
}